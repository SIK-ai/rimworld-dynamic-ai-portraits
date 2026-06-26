import sys

def check_braces(filename):
    with open(filename, 'r') as f:
        content = f.read()

    stack = []
    line_num = 1
    for i, char in enumerate(content):
        if char == '\n':
            line_num += 1
        elif char == '{':
            stack.append((char, line_num))
        elif char == '}':
            if not stack:
                print(f"Error: Unmatched '}}' at line {line_num}")
                return False
            stack.pop()

    if stack:
        print(f"Error: Unmatched '{{' from line {stack[-1][1]}")
        return False

    print("Braces are balanced.")
    return True

if __name__ == '__main__':
    if not check_braces(sys.argv[1]):
        sys.exit(1)
