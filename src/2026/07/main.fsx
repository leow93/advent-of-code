#load "../../utils/Utils.fsx"

open Utils
open System.Text.RegularExpressions

type Instruction =
    | Coord of id: string * coords: Coord
    | Relative of id: string * deltas: Coord * targetId: string
    | Between of id: string * id1: string * id2: string

and Coord = int * int

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        // Skip group 0 (the full match) and return the captured groups as a list
        Some [ for g in m.Groups -> g.Value ].Tail
    else
        None

let (|Int|_|) (str: string) =
    match System.Int32.TryParse(str) with
    | true, value -> Some value
    | false, _ -> None

let parseInstruction line =
    match line with
    | Regex @"^([A-Z]+) is at (-?\d+),(-?\d+)$" [ id; Int x; Int y ] -> Some(Coord(id, (x, y)))

    | Regex @"^([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)$" [ id; Int dx; Int dy; target ] ->
        Some(Relative(id, (dx, dy), target))

    | Regex @"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$" [ id; id1; id2 ] -> Some(Between(id, id1, id2))

    | _ -> None

let getId ins =
    match ins with
    | Coord(id, _) -> id
    | Relative(id, _, _) -> id
    | Between(id, _, _) -> id

let parseInstructions (lines: string array) : list<Instruction> =
    lines |> List.ofArray |> List.choose parseInstruction

let buildGraph instructions : Map<string, Instruction> =
    instructions |> List.map (fun ins -> getId ins, ins) |> Map.ofList

let resolve id graph =
    let rec loop visited id =
        if Set.contains id visited then
            Error $"Cycle detected involving '{id}'"
        else
            let v = Set.add id visited

            match graph |> Map.tryFind id with
            | None -> Error $"Missing node {id}"
            | Some(Coord(_, coords)) -> Ok coords
            | Some(Relative(_, (dx, dy), parentId)) -> loop v parentId |> Result.map (fun (px, py) -> px + dx, py + dy)
            | Some(Between(_, id1, id2)) ->
                match loop v id1, loop v id2 with
                | Ok(x1, y1), Ok(x2, y2) -> Ok((x1 + x2) / 2, (y1 + y2) / 2)
                | Error e, _
                | _, Error e -> Error e

    loop Set.empty id

let partOne = buildGraph >> resolve "SHOVEL"

let input = Input.readLines ()
input |> parseInstructions |> partOne |> printfn "Part 1: %A"
