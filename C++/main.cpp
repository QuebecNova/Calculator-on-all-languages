#include <iostream>
#include <string>
#include <sstream>
#include <cmath>

static void logError()
{
	std::cout << "Invalid expression" << "\n\n";
}

static int parseExpression(std::string &exp, double &num1, double &num2, char &op)
{
	std::string::size_type npos;
	for (char c : "*-+/!^")
	{
		npos = exp.find(c);
		if (std::string::npos != npos)
			break;
	}
	if (std::string::npos == npos)
	{
		return 1;
	}
	op = exp[npos];

	std::string num1substr = exp.substr(0, npos);
	std::string num2substr = exp.substr(npos + 1, exp.size());

	if (!num1substr.empty())
	{
		std::stringstream(num1substr) >> num1;
	}
	if (!num2substr.empty())
	{
		std::stringstream(num2substr) >> num2;
	}

	if (num1 < 0.0 || (op == '!' && static_cast<int>(num1) != num1) || (op != '!' && num2 < 0))
	{
		return 1;
	}

	return 0;
}

static double calculate(float num1, float num2, char op)
{
	double result{};
	switch (op)
	{
	case '*':
		result = num1 * num2;
		break;
	case '-':
		result = num1 - num2;
		break;
	case '+':
		result = num1 + num2;
		break;
	case '/':
		result = num1 / num2;
		break;
	case '^':
		result = pow(num1, num2);
		break;
	case '!':
		result = 1;
		for (int i = num1; i > 0; i--)
		{
			result = result * i;
		}
		break;
	}

	return result;
}

int main()
{
	std::cout << "Calculator:\n\n";
	while (true)
	{
		std::cout << "Write your expression: ";
		std::string expression;
		std::cin >> expression;

		char op;
		double num1{};
		double num2{};
		int code = 0;

		code = parseExpression(expression, num1, num2, op);
		if (code == 1)
		{
			logError();
			continue;
		}

		double result = calculate(num1, num2, op);

		std::cout << expression << " = " << result << "\n\n";
	}

	return 0;
}