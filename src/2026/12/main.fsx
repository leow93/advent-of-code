#load "../../utils/Utils.fsx"

open Utils

type Cell =
    | Wall
    | Path

type Room =
    { Id: char
      Mundane: Cell list list
      Recursive: char list list }

type Rooms = Map<char, Room>

let chooseCell =
    function
    | '.' -> Some Path
    | '#' -> Some Wall
    | _ -> None

let parseMundane m =
    m
    |> Strings.split "\n"
    |> List.ofArray
    |> List.map (Strings.toCharArray >> List.ofArray >> List.choose chooseCell)

let parseRecursive m =
    m
    |> Strings.split "\n"
    |> List.ofArray
    |> List.map (Strings.toCharArray >> List.ofArray)

let parse input : Rooms =
    input
    |> Strings.split "\n\n\n"
    |> Array.choose (fun txt ->
        printfn "%s" txt

        match txt |> Strings.split "\n\n" with
        | [| room; recursive; mundane |] ->
            let roomId = room[6]

            Some(
                roomId,
                { Id = roomId
                  Recursive = parseRecursive recursive
                  Mundane = parseMundane mundane }
            )
        | _ -> None)
    |> Map.ofArray

type Range = { Lo: int; Hi: int }

type GridRange = { X: Range; Y: Range }

let buildRanges rooms grid offset size gridSize =
    grid
    |> List.mapi (fun i row ->
        row
        |> List.mapi (fun j cell ->
            let loX = fst offset + i * (size / gridSize)
            let hiX = fst offset + (i + 1) * (size / gridSize)
            let loY = snd offset + j * (size / gridSize)
            let hiY = snd offset + (j + 1) * (size / gridSize)

            printfn "size=%d, gridSize = %d" size gridSize
            printfn "%d %d" loX hiX
            printfn "%d %d" loY hiY

            { X = { Lo = loX; Hi = hiX }
              Y = { Lo = loY; Hi = hiY } },
            Map.find cell rooms))
    |> List.concat

let rangeIsSingle r =
    r.X.Hi - r.X.Lo = 1 && r.Y.Hi - r.Y.Lo = 1

// does this need one more expansion?
let deployMundane range cell : Cell option =
    printfn "deploying mundane"
    printfn "%A %A %A" x y cell

    let md =
        cell.Mundane
        |> List.mapi (fun i row -> row |> List.mapi (fun j cell -> (i + fst offset, j + snd offset), cell))
        |> List.concat
        |> Map.ofList


    md |> Map.tryFind (x, y)

let getRoom (rooms: Rooms) startingRoomId (x, y) size recursions =
    let totalSize = pown size (recursions + 2)
    let initialRoom = rooms |> Map.find startingRoomId

    // take current ranges and find the cell containing our target.
    let rec inner ranges currRoom =
        let next =
            ranges
            |> List.tryFind (fun (range, _) -> range.X.Lo <= x && x < range.X.Hi && range.Y.Lo <= y && y < range.Y.Hi)

        match next with
        | None -> None
        | Some(range, cell) when rangeIsSingle range -> deployMundane range cell
        | Some(range, cell) ->
            // size needs to be previous size / overall grid size
            let currSize = range.X.Hi - range.X.Lo

            let nextRanges =
                buildRanges rooms cell.Recursive (range.X.Lo, range.Y.Lo) currSize size

            inner nextRanges cell

    let ir = buildRanges rooms (initialRoom.Recursive) (0, 0) totalSize size

    inner ir initialRoom

// all rooms are square
let size (rooms: Rooms) =
    let x = rooms |> Map.values |> Array.ofSeq |> Array.head
    x.Recursive.Length

let partOne (rooms: Rooms) =
    // all rooms are square
    let s = size rooms

    [ (0, 0); (2, 70) ]
    |> List.iter (fun (x, y) ->
        let result = getRoom rooms 'T' (x, y) s 1
        printfn "(%d,%d) = %A" x y result)

let input = Input.readText ()

input |> parse |> partOne
