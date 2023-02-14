import os
import judgerWrapper


any_addr = "0.0.0.0"
host_port = 23000
guest_port = 23001

def main():
    print(os.getcwd())
    __judger = judgerWrapper.std_thread()
    __judger.debug_ai = True
    __judger.debug_logic = True
    __judger.create_human(0, any_addr, host_port)
    __judger.create_human(1, any_addr, guest_port)
    path = input("Enter path of executable. Make sure the two clients are installed.")
    #path = 'backend/main'
    __judger.start_game(path, "record.json")


if __name__ == "__main__":
    main()