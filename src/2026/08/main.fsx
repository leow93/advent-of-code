#load "../../utils/Utils.fsx"

open Utils
open System

type Pass =
    { Seed: string
      Start: int64
      Length: int }

let parse (lines: string array) =
    match lines |> List.ofArray with
    | [ a; b; c ] ->
        let seed = Strings.replace "Seed: " "" a
        let start = Strings.replace "Password start: " "" b
        let len = Strings.replace "Password length: " "" c

        match Int64.TryParse start, Int32.TryParse len with
        | (true, start), (true, len) ->
            Ok
                { Seed = seed
                  Start = start
                  Length = len }
        | _ -> Error $"Invalid start {start} or length {len}"
    | _ -> Error "Invalid data"

let reverse (s: string) = s.ToCharArray() |> Array.rev |> String

let isqrt (n: int64) =
    let mutable r = n |> float |> sqrt |> int64

    while (r + 1L) * (r + 1L) <= n do
        r <- r + 1L

    while r * r > n do
        r <- r - 1L

    r

let charAt (seed: string) (index: int64) =
    let len = int64 seed.Length

    let rec loop i =
        if i < len then
            seed.[int i]
        else
            let d = i - len
            let k = (isqrt (1L + 8L * d) - 1L) / 2L + 1L
            let blockStart = len + k * (k - 1L) / 2L
            let offset = i - blockStart
            loop ((2L * k - 2L) - offset)

    loop index

let solveFast (seed: string) (start1Based: int64) (length: int) =
    let start = start1Based - 1L
    Array.init length (fun offset -> charAt seed (start + int64 offset)) |> String

let partOne data =
    match data with
    | Error _ -> None
    | Ok pass ->
        let mutable s = pass.Seed
        let mutable n = 1

        while int64 s.Length < pass.Start + int64 pass.Length do
            let sub = s.Substring(n - 1, n)
            s <- s + reverse sub
            n <- n + 1

        s.Substring(int pass.Start - 1, pass.Length) |> Some

let partTwo targetAddendum data =
    match data with
    | Error _ -> None
    | Ok pass -> solveFast pass.Seed (pass.Start + targetAddendum) pass.Length |> Some


let parsed = Input.readLines () |> parse
parsed |> partOne |> printfn "Part 1 (brute): %A"

parsed
|> Result.map (fun p -> solveFast p.Seed p.Start p.Length)
|> printfn "Part 1 (fast):  %A"

parsed |> partTwo 100_000_000_000_000L |> printfn "Part 2: %A"
