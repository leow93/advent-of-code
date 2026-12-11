#load "../../utils/Utils.fsx"

open Utils
open System.Text.RegularExpressions

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        Some [ for g in m.Groups -> g.Value ] |> Option.map List.tail
    else
        None

let parseLine line =
    match line with
    | Regex @"acc = acc \+ (-?\d+)(?: if acc ([<>]) (-?\d+))?" [ a; op; b ] ->
        let f = fun x -> x + int64 a

        match op with
        | "<" -> Some(f, fun x -> x < int64 b)
        | ">" -> Some(f, fun x -> x > int64 b)
        | _ -> Some(f, fun _ -> true)

    | Regex @"acc = (-?\d+) - acc(?: if acc ([<>]) (-?\d+))?" [ a; op; b ] ->
        let f = fun x -> int64 a - x

        match op with
        | "<" -> Some(f, fun x -> x < int64 b)
        | ">" -> Some(f, fun x -> x > int64 b)
        | _ -> Some(f, fun _ -> true)

    | _ -> None


let parse lines =
    lines |> List.ofArray |> List.choose parseLine

let run x (f, cond) = if (not << cond) x then x else f x

let partOne = List.fold run 2026L

let input = Input.readLines ()
input |> parse |> partOne |> printfn "Part 1: %d"
