let add (x: int) (y: int) = x + y
let add' = fun x y -> x + y
let add'' x = fun y -> x + y

let add5 = add 5
add5 10

let operation number = (2. * (number + 3.)) ** 2.

let add3 = (+) 3.
let times2 = (*) 2.
let pow2 number = number ** 2.

let operation' number =
    number
    |> add3
    |> times2
    |> pow2

let (>>) f g =
    fun x ->
        x
        |> f
        |> g

let operation'' =
    add3
    >> times2
    >> pow2