#load "../../utils/Utils.fsx"

open Utils

let parse (lines: string array) : list<int> =
    lines
    |> List.ofArray
    |> List.choose (fun s ->
        match System.Int32.TryParse s with
        | true, x -> Some x
        | false, _ -> None)

let count m y =
    match m |> Map.tryFind y with
    | Some x -> m |> Map.add y (x + 1)
    | None -> m |> Map.add y 1

let partOne input =
    input
    |> parse
    |> List.fold count Map.empty
    |> Map.toList
    |> List.sortByDescending (fun (_, count) -> count)
    |> List.take 3
    |> List.map fst
    |> function
        | [ a; b; c ] -> a * b * c
        | _ -> 0

let partTwo input =
    input
    |> parse
    |> List.fold count Map.empty
    |> Map.toList
    |> List.sortBy (fun (_, count) -> count)
    |> List.take 3
    |> List.map fst
    |> function
        | [ a; b; c ] -> a * b * c
        | _ -> 0

let input = Input.readLines ()
partOne input |> printfn "Part 1: %A"
partTwo input |> printfn "Part 2: %A"
