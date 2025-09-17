// Product types
type Day = {
    DayOfM: int
    Month: int
}

type Person = {
    Name: string
    Age: int
} with
    static member (+) ({Name = n1; Age = a1},{Name = n2; Age = a2}) =
        {Name = n1 + n2; Age = a1 + a2}

let me: Person = {
    Name = "kekny"
    Age = 26
}

me.Name

let addOneToAge p = {
    p with Age = p.Age + 1
}

addOneToAge me

type Duo = {Person1: Person; Person2: Person}
type Duo' = Person * Person
let dosmth: Duo' =
    (me, addOneToAge me)

let duo = {|Person1 = me; Person2 = addOneToAge me|}

let yesOrNo bool =
    if bool then "Yes" else "No"

// Pattern matching
let yesOrNo' bool =
    match bool with
    | true -> "Yes"
    | false -> "No"

let yesOrNo'' = function
    | true -> "Yes"
    | false -> "No"

let yesOrNo''' bool =
    (function
    | true -> "Yes"
    | false -> "No") bool

let isEven = function
    | x when x % 2 = 0 -> true
    | _ -> false

let isEven' x =
    x % 2 = 0

let translateFizzBuzz = function
    | "Fizz" -> string 3
    | "Buzz" -> string 5
    | "FizzBuzz" -> string 15
    | x -> x

translateFizzBuzz "FizzBuzz"

// Sum types

type Suit = | Hearts | Clubs | Spades | Diamonds

type NormalRectangle = {_base: double; height: double}

let area { _base = b; height = h } = b*h

let area' (b,h) = b*h

type Rectangle =
    | Normal of NormalRectangle
    | Square of side:double

module Rectangle =
    let area = function
        | Normal {_base = b; height =h} -> b*h
        | Square s -> s ** 2.

type Shape =
    | Rectangle of Rectangle
    | Triangle of _base:double * height:double
    | Circle of radius:double
    | Dot

let circle = Circle 2.
let triangle = Triangle (2., 4.)
let rect = Rectangle (Normal {_base = 2; height = 4})

open System

module Shape =
    let area = function
        | Rectangle rect -> Rectangle.area rect
        | Triangle (b,h) -> b * h / 2.
        | Circle r -> r ** 2. * Math.PI
        | Dot -> 1.

Shape.area circle
Shape.area triangle
Shape.area rect

type OrderId = OrderId of int

let incrementOrderId (OrderId id) =
    OrderId <| id + 1

let incrementOrderId' =
    fun (OrderId id) ->
        OrderId <| id + 1

type Option<'a> =
    | Some of 'a
    | None

let translateFizzBuzz' = function
    | "Fizz" -> Some 3
    | "Buzz" -> Some 5
    | "FizzBuzz" -> Some 15
    | x -> None

let hasValue = function
    | Some _ -> true
    | None -> false

let inline add x y = x + y

add 3 5
// x + y

let add' x y = x + y

add' 3 5
// add' 3 5

me + addOneToAge me

//Array, mutable
[|1;2;3;4;5;6;7;8;9;10|]
let arr = [|1..10|]
arr.[0] <- 5

//Linked list, immutable
[1;2;3;4;5;6]
[1..10]
[1. ..0.1.. 10.]
['a' .. 'z']

// List
//type LinkedList<'a> =
//    | ([])
//    | (::) of head:'a * tail:'a list

let empty = []

let addToList x xs =
    x::xs

let sampleList = [2;3;4]
addToList 1 sampleList // [1;2;3;4]

let getFirstItem = function
    | x::_ -> Some x
    | _ -> None

let getFirstItem' list =
    List.head

let x: int list = List.head [] // Exception

let rec doWithEveryItem f = function
    | x::xs ->
        f x
        doWithEveryItem f xs
    | [] -> ()

let printEveryItem list =
    doWithEveryItem (printfn "%O") list

let printEveryItem' list =
    list
    |> List.iter (printfn "%O")

let stringifyList (list: int list) =
    list
    |> List.map string

[1..10]
|> stringifyList

open Microsoft.FSharp.Core

Some 42
|> Option.map string

[1..10]
let sum list =
    list
    |> List.fold (fun acc curr -> acc + curr) 0

let sum' list =
    list
    |> List.fold (+) 0

let reduce list =
    list
    |> List.reduce (+)

let inline sum'' list =
    List.sum list

let devideInt num den =
    match num % den with
    | 0 -> Some <| num / den
    | _ -> None

let devideBy2 =
    devideInt 2

24
|> devideBy2
|> Option.bind devideBy2

let myBind f = function
    | Some x -> x f
    | None -> None

exception CannotConnectException of Uri

let handle f =
    try
        f ()
    with
    | CannotConnectException uri -> ()
    | :? System.ArgumentException as e -> printfn "%s" e.Message

raise (CannotConnectException (Uri "https://whatever.com"))

type WithdrawalError =
    | InsufficientFunds of double
    | WrongPIN

type Result<'Ok, 'Error> =
    | Ok of 'Ok
    | Error of 'Error

type Option'<'Ok> =
    | Some of 'Ok
    | None

let result = Error (InsufficientFunds 10.)

