'''
裁判程序
'''

#pylint: disable = W0702
#pylint: disable = C0412
#pylint: disable = R1702
#pylint: disable = R0914

from __future__ import annotations
import os
import sys
import threading
import shlex
import subprocess
import json
import time
from typing import TextIO
#from typing_extensions import override
#import fcntl
import judgerWrapper
from typing import Optional
import rserver

class Judger(threading.Thread):
    '''
    和逻辑及控制器通信的线程
    '''
    def __init__(self, command: str, std_buffer: judgerWrapper.std_thread, debug_logic=False, debug_ai=False):
        '''
        线程初始化
        '''
        threading.Thread.__init__(self)
        self.mutex_num = threading.Lock()
        self.mutex_buffer = threading.Lock()
        self.mutex_listen = threading.Lock()
        self.event = threading.Event()
        self.time_limit = 20
        self.length_limit = 2048
        self.listen_list = [] #监听列表
        self.active_list:list[int] = [] #存活AI列表
        self.player_list = [] #玩家列表
        self.player_num = 0
        self.end_tag = False
        self.std_buffer = std_buffer
        self.replay = None
        self.debug_logic = debug_logic
        self.debug_ai = debug_ai
        self.now_state = 0
        #尝试启动逻辑进程并检测异常
        cmd_list = shlex.split(command)
        try:
            self.subpro = subprocess.Popen(cmd_list, stdout=subprocess.PIPE,\
                stdin=subprocess.PIPE, universal_newlines=True)
        except Exception as e:
            print("Error =", e, file=sys.stderr)
            self.end_tag = True
            self.std_buffer.logic_start_error(command)
        else:
            self.time_thread = Time_thread(self, self.time_limit)
            self.time_thread.start()
            self.std_buffer.logic_start_normal()

    def set_replay(self, replay_path: str):
        '''
        设置游戏replay路径
        '''
        self.replay = replay_path

    def awake(self):
        '''
        确保所有ai进程退出后唤醒线程发送消息
        '''
        self.mutex_num.acquire()
        self.player_num = self.player_num-1
        if self.player_num == 0:
            self.event.set()
        self.mutex_num.release()

    def init(self, player_list: list[Optional[rserver.RServer]]):
        '''
        初始化
        '''
        self.player_list = player_list
        self.player_num = len(player_list)
        for player_thread in self.player_list:
            assert player_thread is not None
            if player_thread.end_tag:
                self.active_list.append(0)
            else:
                self.active_list.append(player_thread.type_tag)
        for player_thread in self.player_list:
            assert player_thread is not None
            player_thread.change_length(self.length_limit)
        self.send_start_error(self.active_list)

    def destroy(self):
        '''
        清理自己
        '''
        try:
            self.subpro.terminate()
        except:
            pass

    def clear_all(self):
        '''
        清理线程
        '''
        self.event.clear()
        for player_thread in self.player_list:
            try:
                if player_thread is not None:
                    player_thread.destory()
            except:#pragma no cover
                pass
        try:
            self.subpro.terminate()
        except:
            pass
        self.time_thread.awake(-1)
        self.time_thread.join()
        self.event.wait(3)

    def write(self, msg):
        '''
        向逻辑发送消息
        '''
        self.mutex_buffer.acquire()
        try:
            assert self.subpro.stdin is not None
            self.subpro.stdin.buffer.write(msg)
            self.subpro.stdin.flush()
        except Exception as e:
            print(e, file=sys.stderr)
            pass
        self.mutex_buffer.release()

    def receive_message(self, data, player_id):
        '''
        接收选手消息后的处理(看效率可能会修改成队列实现)
        '''
        player_message_dict = {'player': player_id, 'content': data}
        if self.debug_ai:#pragma no cover
            self.std_buffer.write(bytes(json.dumps(player_message_dict), encoding='utf-8'))
        send_flag = False
        self.mutex_listen.acquire()
        for listen_id in self.listen_list:
            if listen_id == player_id:
                send_flag = True
                break
        self.mutex_listen.release()
        if send_flag:
            self.write(convert_byte(json.dumps(player_message_dict)))

    def send_message(self, send_goal, logic_data: bytes):
        '''
        解析json并发送消息
        '''
        if self.debug_logic:#pragma no cover
            self.std_buffer.write(logic_data)
        if send_goal != -1:
            try:
                assert send_goal >= 0
                assert send_goal < self.player_num
            except:
                self.clear_all()
                self.std_buffer.logic_goal_error(send_goal)
                return True
            else:
                web_player = self.player_list[send_goal]
                if web_player is not None:
                    web_player.write(logic_data)
                return False
        try:
            data = json.loads(logic_data)
            game_state = data['state']
            self.now_state = game_state
        except:
            self.clear_all()
            self.std_buffer.logic_decode_error(logic_data.decode())
            return True
        if not isinstance(game_state, int):
            self.clear_all()
            self.std_buffer.logic_decode_error(logic_data.decode())
            return True
        if game_state > 0:
            self.mutex_listen.acquire()
            try:
                self.listen_list = data['listen']
                send_list = data['player']
                data_list = data['content']
            except:
                self.clear_all()
                self.std_buffer.logic_decode_error(logic_data.decode())
                return True
            self.mutex_listen.release()
            for player_index, content in enumerate(data_list):
                try:
                    web_player =  self.player_list[send_list[player_index]]
                    if web_player is not None:
                        web_player.write(\
                        bytes(content, encoding="utf-8"))
                except:
                    self.clear_all()
                    self.std_buffer.logic_send_error(logic_data.decode())
                    return True
            self.time_thread.awake(game_state)
        elif game_state < 0:
            self.clear_all()
            try:
                end_str = data['end_info']
            except:
                self.std_buffer.logic_decode_error(logic_data.decode())
            else:
                self.std_buffer.write(convert_byte(end_str))
                self.std_buffer.set_end_tag()
        else:
            if data.__contains__('time'):
                self.time_limit = data['time']
                self.time_thread.change(self.time_limit)
            if data.__contains__('length'):
                self.length_limit = data['length']
                for player_thread in self.player_list:
                    if player_thread is not None:
                        player_thread.change_length(self.length_limit)
        return game_state < 0

    def send_start_error(self, active_list: list[int]):
        '''
        向逻辑发送启动异常信息
        '''
        error_data = {'player_list': active_list, 'player_num': len(active_list),\
                        'replay': self.replay}
        self.write(convert_byte(json.dumps(error_data)))

    def send_run_error(self, player_id):
        '''
        向逻辑发送运行异常信息
        '''
        error_content = {'player': player_id, 'state': self.now_state, 'error': 0, 'error_log': "RUN ERROR"}
        error_data = {'player': -1, 'content': json.dumps(error_content)}
        self.write(convert_byte(json.dumps(error_data)))

    def send_timeout_error(self, state):
        '''
        向逻辑发送超时信息
        '''
        return
        for player_id in self.listen_list:
            error_content = {'player': player_id, 'state':state , 'error': 1, 'error_log': "TIMEOUT ERROR"}
            error_data = {'player': -1, 'content': json.dumps(error_content)}
            self.write(convert_byte(json.dumps(error_data)))

    #@override
    def run(self):
        '''
        监听逻辑发送的消息
        '''
        
        while True:
            try:
                assert self.subpro.stdout is not None
                read_buffer = self.subpro.stdout.buffer
                data_len = int.from_bytes(read_buffer.read(4), byteorder='big', signed=True)
                send_goal = int.from_bytes(read_buffer.read(4), byteorder='big', signed=True)
                data = read_buffer.read(data_len)
            except:
                #逻辑进程崩溃
                self.clear_all()
                self.std_buffer.logic_run_error()
                break
            else:
                if data_len != 0:
                    end_tag = self.send_message(send_goal, data)
                    if end_tag:
                        break
                else:
                    return_code = self.subpro.poll()
                    if return_code is not None:
                        self.clear_all()
                        self.std_buffer.logic_run_error()
                        break



class Time_thread(threading.Thread):
    '''
    用来计时的线程
    '''
    def __init__(self, judger, time_limit):
        '''
        初始化
        '''
        threading.Thread.__init__(self)
        self.time_limit = time_limit
        self.start_time = time.time()
        self.judger = judger
        self.state = 0
        self.now_state = 0
        self.event = threading.Event()
        self.mutex = threading.Lock()
        self.event.clear()

    def change(self, time_limit):
        '''
        修改时间限制
        '''
        self.mutex.acquire()
        self.time_limit = time_limit
        self.mutex.release()

    def awake(self, state):
        '''
        唤醒线程
        '''
        self.mutex.acquire()
        self.state = state
        self.event.set()
        self.mutex.release()

    def run(self):
        while True:
            self.event.wait()
            self.mutex.acquire()
            self.now_state = self.state
            if self.state == -1:
                self.mutex.release()
                break
            self.mutex.release()
            #开始计时
            self.start_time = time.time()
            while True:
                self.mutex.acquire()
                if self.now_state == self.state:
                    end_time = time.time()
                    if end_time-self.start_time >= self.time_limit:
                        self.judger.send_timeout_error(self.now_state)
                        self.mutex.release()
                        break
                else:
                    self.mutex.release()
                    break
                self.mutex.release()
            self.mutex.acquire()
            if self.now_state == self.state:
                self.event.clear()
            self.mutex.release()


def system_convert():
    '''
    获取命令行参数
    '''
    argv_len = len(sys.argv)
    logic_command = sys.argv[1].replace("+", " ")
    path_list = [command_str.replace("+", " ") for command_str in sys.argv[2:argv_len-1]]
    replay_path = sys.argv[argv_len-1]
    return logic_command, path_list, replay_path

def convert_byte(data_str: str):
    '''
    传输数据的时候加数据长度作为数据头
    '''
    msg_len = len(data_str)
    msg = msg_len.to_bytes(4, byteorder='big', signed=True)
    msg += bytes(data_str, encoding="utf8")
    return msg

