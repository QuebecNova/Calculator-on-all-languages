#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <float.h>
#include <math.h>

#define true 1

#define FNOT_ASSIGNED FLT_MAX
#define CNOT_ASSIGNED '\0'

int logError()
{
    printf("Invalid expression. Terminating...");
    return 1;
}

int parseExpression(char exp[50], float *num1, float *num2, char *op)
{
    char operations[] = "+-*/!^";
    int op_position = -1;
    for (int i = 0; i < strnlen(exp, 50); i++)
    {
        char c = exp[i];
        if (strchr(operations, c) != NULL)
        {
            *op = c;
            op_position = i;
            break;
        }
    }
    if (*op == CNOT_ASSIGNED)
    {
        return 1;
    }
    char charNum1[10];
    char charNum2[10];

    strncpy(charNum1, exp, op_position);
    charNum1[op_position] = '\0';
    strcpy(charNum2, exp + op_position + 1);

    if (strlen(charNum1) != 0)
    {
        *num1 = atof(charNum1);
    }
    else
    {
        return 1;
    }

    if (strlen(charNum2) != 0)
    {
        *num2 = atof(charNum2);
    }
    else if (strlen(charNum2) == 0 && *op != '!')
    {
        return 1;
    }
    if (*op == '!' && (int)*num1 == num1) {
        return 1;
    }

    return 0;
}

float calculate(float *num1, float *num2, char *op)
{
    float result = 0.0f;
    switch (*op)
    {
    case '+':
        result = *num1 + *num2;
        break;
    case '-':
        result = *num1 - *num2;
        break;
    case '*':
        result = *num1 * *num2;
        break;
    case '/':
        result = *num1 / *num2;
        break;
    case '^':
        result = pow(*num1,*num2);
        break;
    case '!':
        result = 1.0f;
        if (*num1 != 0.0f) {
            for (int i = *num1; i > 0; i--)
            {
                result *= i;
            }
        }
        break;
    }

    return result;
}

int main()
{
    printf("Calculator\n\n");
    while (true)
    {
        printf("Write your expression: ");
        char expression[50];
        scanf("%s", expression);

        char op = CNOT_ASSIGNED;
        float num1 = FNOT_ASSIGNED;
        float num2 = FNOT_ASSIGNED;
        int code = 0;

        code = parseExpression(expression, &num1, &num2, &op);
        if (code == 1)
        {
            logError();
            continue;
        }

        float result = calculate(&num1, &num2, &op);

        printf("%s = %f\n\n", expression, result);
    }

    return 0;
}