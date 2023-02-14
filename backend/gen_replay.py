
import sys

def perror(buffer: str):
    print(buffer, file = sys.stderr)

def docstring():
    perror("Backend logic generated record file to replay file generator. ")
    perror("Usage: \t\t%s SRC DEST" % sys.argv[0])
    perror("\t\t%s --help" % sys.argv[0])
    perror("Options: ")
    perror("\t\t --help \t Display this help message and exit.")
    perror("")
    perror("")
    perror("It merely adds frontend header to SRC, in a way")
    perror("that DEST could be recognized by the player.")
    perror("")
    perror("Warning: It is your responsiblity to ensure that")
    perror("SRC is a json array of incremental scenic messages.")
    pass

def main():
    argc = len(sys.argv)
    if argc == 1 or argc >=4:
        docstring()
        exit(1)
    if argc == 2 and sys.argv[1] == "--help":
        docstring()
        exit(0)
    if sys.argv[1] != "--":
        src = open(sys.argv[1], mode = "r")
    else:
        src = sys.stdin
    dest = open(sys.argv[2], mode = "w")
    dest.write("{\"message\":\"init_replay_player\",\"replay_data\":")
    arr = src.read()
    src.close()
    dest.write(arr)
    dest.write("}")
    dest.close()
    


if __name__ == "__main__":
    main()