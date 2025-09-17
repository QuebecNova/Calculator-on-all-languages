    namespace Calc

    open System

    type Operator = Add | Subtract | Multiply | Divide | Exponent | Factorial | Undefined
    type Expression =
        | Binary of float * Operator * float
        | Unary of float * Operator

    module Calculator =
        let operators: List<char> = ['+'; '-'; '*'; '/'; '^'; '!']

        let tryParse (input: string): Result<Expression, string> =
            match input.Trim() with
            | "" -> Error "The input is empty"
            | originalStr ->
                let str, isNum1Negative =
                    match originalStr.[0] with
                    | '-' -> (originalStr.[1..], true)
                    | _ -> (originalStr, false)
                match str |> Seq.tryFind (fun c -> List.contains c operators) with
                | Some opChar ->
                    let opIndex = str.IndexOf opChar

                    let num1Str = str.[0..opIndex-1].Trim()
                    let num2Str = str.[opIndex+1..].Trim()

                    let op: Operator =
                        match opChar with
                        | '+' -> Add
                        | '-' -> Subtract
                        | '*' -> Multiply
                        | '/' -> Divide
                        | '^' -> Exponent
                        | '!' -> Factorial
                        | _ -> Undefined
                    if op = Undefined then Error "Operator is not found"
                    else
                    match Double.TryParse num1Str, Double.TryParse num2Str with
                        | (true, num1), (true, num2) when op <> Factorial && isNum1Negative ->
                            Ok (Binary(-num1, op, num2))
                        | (true, num1), (true, num2) when op <> Factorial ->
                            Ok (Binary(num1, op, num2))
                        | (true, num1), _ when op = Factorial && num1 >= 0 && not isNum1Negative ->
                            Ok (Unary(num1, op))
                        | _ -> Error "Invalid expression"
                | None -> Error "Operator is not found"
        let calculate = function
            | Binary (num1, Add, num2) -> Ok (num1 + num2)
            | Binary (num1, Subtract, num2) -> Ok (num1 - num2)
            | Binary (num1, Multiply, num2) -> Ok (num1 * num2)
            | Binary (num1, Divide, num2) -> if num2 = 0 then Error "Cannot divide by 0" else Ok (num1 / num2)
            | Binary (num1, Exponent, num2) -> Ok (num1 ** num2)
            | Binary (_, Factorial, _) -> Error "Factorial should be unary"
            | Binary (_, Undefined, _) -> Error "Invalid expression"

            | Unary (num, Factorial) ->
                match num with
                | num when num > 1000 -> Ok Double.PositiveInfinity
                | num when num = 0 -> Ok 1.0
                | num ->
                    [1..int num]
                    |> List.map float
                    |> List.reduce (*)
                    |> Ok
            | Unary (_, _) -> Error "Unsupported expression"

        let rec start () =
            printf "Write your expression: "

            let input = Console.ReadLine()
            let parsedExpression = tryParse input

            match parsedExpression with
            | Ok exp ->
                let result = calculate exp
                match result with
                | Ok num ->
                    printfn $"{input} = {num}\n"
                | Error msg ->
                    printfn $"Error: {msg}\n"
            | Error msg ->
                printfn $"Error: {msg}\n"
            start ()

    module Program =
        [<EntryPoint>]
        let main args =
            printfn "Calculator\n"
            Calculator.start ()
            0
