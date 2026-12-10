#load "../../utils/Utils.fsx"

open Utils
open System.Collections.Generic

type Cell =
    | Shelter
    | Robot
    | Crystal
    | Path

type Coord = int * int
type Grid = Map<Coord, Cell>

let parseRegion (s: string) : Grid =
    Strings.split "\n" s
    |> List.ofArray
    |> List.mapi (fun i row ->
        row
        |> Strings.toCharArray
        |> List.ofArray
        |> List.mapi (fun j ch ->
            let cell =
                match ch with
                | '#' -> Crystal
                | '@' -> Robot
                | 'S' -> Shelter
                | _ -> Path

            (i, j), cell))
    |> List.concat
    |> Map.ofList

let parse input : Grid list =
    input |> Strings.split "\n\n" |> List.ofArray |> List.map parseRegion

let regions = Input.readText () |> parse

let nextCells region (coord: Coord) : Coord list =
    let x, y = coord

    [ x - 1, y; x + 1, y; x, y - 1; x, y + 1 ]
    |> List.choose (fun c ->
        match region |> Map.tryFind c with
        | None
        | Some Robot
        | Some Crystal -> None
        | Some _ -> Some coord)


let solveBot (region: Grid) (start: Coord) =
    let visited = HashSet()
    let queue = Queue()
    queue.Enqueue(start, 0)
    visited.Add start |> ignore

    let rec loop () =
        match queue.TryDequeue() with
        | false, _ -> failwithf "empty"
        | true, (coord, length) ->
            match Map.tryFind coord region with
            | None -> loop ()
            | Some x when x = Shelter -> length
            | Some _ ->
                visited.Add coord |> ignore

                nextCells region coord
                |> Seq.filter (visited.Contains >> not)
                |> Seq.iter (fun coord -> queue.Enqueue(coord, length + 1))

                loop ()

    loop ()

// Naive solution that doesn't factor in bots moving at the same time, nor that other bots will have taken
// up residence in a Shelter.
// This works because each region has segments and only one robot and shelter exist in each segment.
let solve region : int64 =
    let bots = region |> Map.filter (fun k v -> v = Robot) |> Map.keys
    bots |> Seq.sumBy (fun b -> solveBot region b)

let partOne (regions: Grid list) =
    regions |> List.fold (fun acc region -> acc * solve region) 1L

regions |> partOne |> printfn "Part 1: %d"
