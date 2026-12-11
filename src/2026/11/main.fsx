#load "../../utils/Utils.fsx"

open Utils
open System.Text.RegularExpressions

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        Some [ for g in m.Groups -> g.Value ] |> Option.map List.tail
    else
        None

type Instruction =
    | Add of int64
    | Subtract of int64

type Condition =
    | Lt of int64
    | Gt of int64


let parseLine line =
    match line with
    | Regex @"acc = acc \+ (-?\d+)(?: if acc ([<>]) (-?\d+))?" [ a; op; b ] ->
        let instr = Add(int64 a)

        match op with
        | "<" -> Some(instr, Some(Lt(int64 b)))
        | ">" -> Some(instr, Some(Gt(int64 b)))
        | _ -> Some(instr, None)

    | Regex @"acc = (-?\d+) - acc(?: if acc ([<>]) (-?\d+))?" [ a; op; b ] ->
        let instr = Subtract(int64 a)

        match op with
        | "<" -> Some(instr, Some(Lt(int64 b)))
        | ">" -> Some(instr, Some(Gt(int64 b)))
        | _ -> Some(instr, None)

    | _ -> None


let parse lines =
    lines |> List.ofArray |> List.choose parseLine

let run x (instr, cond) =
    match instr, cond with
    | Add y, Some(Lt z) when x < z -> x + y
    | Add _, Some(Lt _) -> x
    | Add y, Some(Gt z) when x > z -> x + y
    | Add _, Some(Gt _) -> x
    | Add y, None -> x + y

    | Subtract y, Some(Lt z) when x < z -> y - x
    | Subtract _, Some(Lt _) -> x
    | Subtract y, Some(Gt z) when x > z -> y - x
    | Subtract _, Some(Gt _) -> x
    | Subtract y, None -> y - x

let partOne = List.fold run 2026L


let reverseInstr instr (lo, hi) =
    match instr with
    | Add y -> lo - y, hi - y
    | Subtract y -> y - hi, y - lo

let clamp (lo, hi) cond =
    match cond with
    | Gt x -> max lo (x + 1L), hi
    | Lt x -> lo, min hi (x - 1L)
    |> fun (l, h) -> if l > h then None else Some(l, h)


// inverted clamp where we flip the condition
let iclamp range cond =
    match cond with
    | Gt x -> clamp range (Lt(x + 1L))
    | Lt x -> clamp range (Gt(x - 1L))

let merge ranges =
    ranges
    |> List.sortBy fst
    |> List.fold
        (fun acc (lo, hi) ->
            match acc with
            | (pLo, pHi) :: xs when lo <= pHi + 1L -> (pLo, max pHi hi) :: xs
            | _ -> (lo, hi) :: acc)
        []
    |> List.rev

let processRanges ranges (instr, cond) =

    // takes a range (lo, hi) and figures out ranges for that instruction which
    // would produce this range.
    // An instruction with no condition simple reverses the instruction and appends it.
    //
    // An instruction with a condition produces 2 ranges:
    // 1. The reversed range where the condition holds
    // 2. The original range where the condition DOES NOT hold.
    let processRange range =
        match cond with
        | None -> [ reverseInstr instr range ]
        | Some c ->

            // 1. The reversed range where the condition holds
            let a = reverseInstr instr range
            // clamp a to where the condition holds
            let a' = clamp a c
            // 2. The original range where the condition DOES NOT hold.
            let b = iclamp range c

            match a', b with
            | Some a, Some b -> [ a; b ]
            | Some a, None -> [ a ]
            | None, Some b -> [ b ]
            | None, None -> []

    List.collect processRange ranges |> merge

let getRanges instructions target =
    let rec loop idx ranges =
        if idx < 0 then
            ranges
        else
            let rs = processRanges ranges (List.item idx instructions)
            loop (idx - 1) rs

    loop (List.length instructions - 1) [ (target, target) ]

let partTwo instructions target =
    getRanges instructions target |> List.sumBy (fun (lo, hi) -> 1L + hi - lo)

let input = Input.readLines ()
let instructions = parse input
partOne instructions |> printfn "Part 1: %d"
partTwo instructions 2026L |> printfn "Part 2: %A"
