import socket
import json
import time

class Message:
    def __init__(self, msgtype,obj_hashid = None, pos = None, *args, **kwargs) -> None:
        self.Type = msgtype
        self.HashCode = obj_hashid
        self.Coord = pos
        self.Timestamp = int(time.time())
    def toJSON(self):
        return json.dumps(self, default=lambda o: o.__dict__, 
            sort_keys=True, indent=4)


sockfd = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

sockfd.connect(('localhost', 23000))

def send(payload):
    sockfd.send(bytes(payload, encoding="utf8"))
def receive():
    msg = sockfd.recv(128)
    print(msg.decode("utf8"))
def new_ant():
    msg = Message(1,-1,(2147483647,2147483647))
    send(msg.toJSON())
def move_ant():
    hashid = input()
    pos = (input(), input())
    msg = Message(2,hashid, pos)
    send(msg.toJSON())
while True:
    type = int(input())
    if type == 0:
        sockfd.close()
        break
    elif type == 1:
        new_ant()
    elif type == 2:
        move_ant()
    receive()
    
