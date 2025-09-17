from typing import TypedDict    , Optional
from math import factorial
from sys import get_int_max_str_digits

class ParsedExpression(TypedDict):
    num1: float
    num2: Optional[float]
    op: str
    invalid: bool


def log_error():
    print("Invalid expression\n")

def parse_expression(exp: str) -> ParsedExpression:

    operators = ('+','-','*','/','^','!')
    pe: ParsedExpression = dict(num1=0.0, num2=None, op='', invalid=True)

    if not exp or exp.isspace():
        return pe

    expectingOp, op_index = False, -1
    for i, c in enumerate(exp):
        if (c == '-' and not expectingOp) or c.isspace():
            continue
        if c in operators:
            if expectingOp:
                pe['op'] = c
                op_index = i
                break
        else:
            expectingOp = True

    if pe['op']:
        try:
            pe['num1'] = float(exp[0:op_index].strip())
            if (pe['op'] != '!'):
                pe['num2'] = float(exp[op_index+1:].strip())
        except ValueError:
            return pe
    else:
        return pe

    if pe['op'] == '/' and pe['num2'] == 0:
        return pe

    if pe['op'] == '!' and (not pe['num1'].is_integer() or pe['num1'] < 0):
        return pe


    pe['invalid'] = False
    return pe

def calculate(pe: ParsedExpression) -> float | int:
    result = 0

    match pe['op']:
        case '+':
            result = pe['num1'] + pe['num2']
        case '-':
            result = pe['num1'] - pe['num2']
        case '*':
            result = pe['num1'] * pe['num2']
        case '/':
            result = pe['num1'] / pe['num2']
        case '^':
            result = pe['num1'] ** pe['num2']
        case '!':
            try:
                if (pe['num1'] > 10000):
                    raise OverflowError
                else:
                    result = factorial(int(pe['num1']))
            except (ValueError, OverflowError):
                result = float('inf')

    return result

def main(end: bool):
    expression = ""
    result = None

    try:
        expression = input("Write your expression: ")
        pe = parse_expression(expression.strip())
        if pe['invalid']: raise ValueError
        result = calculate(pe)
    except ValueError:
        log_error()
    except KeyboardInterrupt:
        end = True
        return end

    if (result is not None):
        print(f"{expression} = {result}\n")
    return end


print("Calculator\n")
end = False
while not end:
    end = main(end)
