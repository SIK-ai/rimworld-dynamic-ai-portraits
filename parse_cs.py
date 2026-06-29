import sys

def check_brackets(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    stack = []
    line_number = 1
    for char in content:
        if char == '\n':
            line_number += 1
        elif char in '{[(':
            stack.append((char, line_number))
        elif char in '}])':
            if not stack:
                print(f"Unmatched closing bracket '{char}' at line {line_number}")
                return False

            top_char, top_line = stack.pop()
            if (char == '}' and top_char != '{') or \
               (char == ']' and top_char != '[') or \
               (char == ')' and top_char != '('):
                print(f"Mismatched brackets: expected to close '{top_char}' from line {top_line}, but found '{char}' at line {line_number}")
                return False

    if stack:
        top_char, top_line = stack.pop()
        print(f"Unmatched opening bracket '{top_char}' from line {top_line}")
        return False

    print(f"{file_path} parsed successfully (brackets balanced).")
    return True

if __name__ == '__main__':
    check_brackets(sys.argv[1])
