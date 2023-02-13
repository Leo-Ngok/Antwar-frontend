import json
import sys
import threading
from typing import Optional
import judger
import rserver
class std_thread(threading.Thread):
    '''
    用来管理标准输入输出的线程
    '''
    def __init__(self):
        '''
        初始化
        '''
        threading.Thread.__init__(self)
        self.judge_thread = None
        self.mutex_out = threading.Lock()
        self.read_buffer = sys.stdin.buffer
        self.end_tag = False
        self.player_thread_list:list[Optional[rserver.RServer]] = []
        self.debug_logic = False
        self.debug_ai = False
        self.logic_start_flag = False

    def logic_run_error(self):
        '''
        逻辑崩溃
        '''
        self.get_error("logic_run_error")

    def logic_decode_error(self, error_str):
        '''
        逻辑解析失败
        '''
        self.get_error("logic_decode_error")

    def logic_goal_error(self, error_goal):
        '''
        逻辑发送目标错误
        '''
        self.get_error("logic_goal_error")

    def logic_send_error(self, error_str):
        '''
        逻辑信息发送失败
        '''
        self.get_error("logic_send_error")

    def logic_start_error(self, error_command):
        '''
        逻辑启动失败
        '''
        self.fail(4)

    def logic_start_normal(self):
        '''
        逻辑正常启动
        '''
        self.success(4)

    def set_end_tag(self):
        '''
        标志线程结束
        '''
        self.end_tag = True

    def success(self, info_type: int, index = -1):
        '''
        发送type成功消息
        '''
        success_dict = {"type": info_type, "success": 1, "index": index}
        self.write(judger.convert_byte(json.dumps(success_dict)))

    def fail(self, info_type: int):
        '''
        发送type失败消息
        '''
        fail_dict = {"type": info_type, "success": 0}
        self.write(judger.convert_byte(json.dumps(fail_dict)))

    def get_error(self, error_log: str):
        '''
        发送游戏error消息
        '''
        error_dict = {"type": 6, "error_log": error_log}
        self.write(judger.convert_byte(json.dumps(error_dict)))

    def write(self, msg: bytes):
        '''
        向标准输出里写msg
        '''
        self.mutex_out.acquire()
        sys.stdout.buffer.write(msg)
        sys.stdout.flush()
        self.mutex_out.release()

    

    def del_ai(self, index: int):
        '''
        删除一个AI
        '''
        try:
            ai = self.player_thread_list[index] 
            assert ai is not None
            ai.destory()
        except:#pragma no cover
            pass
        self.player_thread_list[index] = None

    def create_human(self, index: int, ip: str, port: int):
        '''
        新建一个人类玩家
        '''
        while len(self.player_thread_list) <= index:
            self.player_thread_list.append(None)
        web_player = rserver.RServer(ip, port, index)
        web_player.build_server()
        web_player.set_std(self)
        self.player_thread_list[index] = web_player

    def start_game(self, command: str, replay: str):
        '''
        开始游戏
        '''
        #self.debug_logic = True
        #self.debug_ai = True
        self.judge_thread = judger.Judger(command, self, bool(self.debug_logic), bool(self.debug_ai))
        if self.judge_thread.end_tag:
            for player_thread in self.player_thread_list:
                assert player_thread is not None
                player_thread.destory()
            self.judge_thread.destroy()
            return False
        self.judge_thread.set_replay(replay)
        for player_thread in self.player_thread_list:
            assert player_thread is not None
            player_thread.set_judger(self.judge_thread)
            player_thread.start()
        self.judge_thread.init(self.player_thread_list)
        self.judge_thread.start()
        return True