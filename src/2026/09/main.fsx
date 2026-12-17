#load "../../utils/Utils.fsx"

open Utils

type Tile =
    | Obstruction
    | Damaged
    | Vertical
    | Horizontal
    | TopRightCorner
    | TopLeftCorner
    | BottomRightCorner
    | BottomLeftCorner

let tileToString t =
    match t with
    | Damaged -> "."
    | BottomLeftCorner -> "L"
    | BottomRightCorner -> "J"
    | Vertical -> "|"
    | Horizontal -> "-"
    | Obstruction -> "#"
    | TopLeftCorner -> "F"
    | TopRightCorner -> "7"


let parse (lines: string array) =
    lines
    |> List.ofArray
    |> List.map (fun line ->
        line
        |> Strings.toCharArray
        |> List.ofArray
        |> List.choose (fun ch ->
            match ch with
            | '#' -> Some Obstruction
            | '.' -> Some Damaged
            | '|' -> Some Vertical
            | '-' -> Some Horizontal
            | '7' -> Some TopRightCorner
            | 'F' -> Some TopLeftCorner
            | 'L' -> Some BottomLeftCorner
            | 'J' -> Some BottomRightCorner
            | _ -> None))

let parsed = Input.readLines () |> parse

let getTrace grid (x, y) =
    match List.tryItem x grid with
    | Some row ->
        match List.tryItem y row with
        | None -> None
        | x -> x
    | _ -> None


let aboveOpen grid (x, y) =
    // above is vertical, TL, TR or damaged.
    let above = getTrace grid (x - 1, y)

    match above with
    | None -> false
    | Some x when x = Vertical || x = TopLeftCorner || x = TopRightCorner || x = Damaged -> true
    | _ -> false

let belowOpen grid (x, y) =
    // below is vertical, BL, BR or damaged.
    let below = getTrace grid (x + 1, y)

    match below with
    | None -> false
    | Some x when x = Vertical || x = BottomLeftCorner || x = BottomRightCorner || x = Damaged -> true
    | _ -> false

let rightOpen grid (x, y) =
    // right is horizontal, TR, BR or damaged
    let right = getTrace grid (x, y + 1)

    match right with
    | None -> false
    | Some x when x = Horizontal || x = TopRightCorner || x = BottomRightCorner || x = Damaged -> true
    | _ -> false


let leftOpen grid (x, y) =
    // left is horizontal, TL, BL or damaged
    let left = getTrace grid (x, y - 1)

    match left with
    | None -> false
    | Some x when x = Horizontal || x = TopLeftCorner || x = BottomLeftCorner || x = Damaged -> true
    | _ -> false

let printGrid grid =
    let printed =
        grid
        |> List.fold (fun acc row -> (row |> List.fold (fun s cell -> s + tileToString cell) acc) + "\n") ""

    printed

let tap f x =
    f x
    x

let aboveConnected grid (x, y) =
    let above = getTrace grid (x - 1, y)

    match above with
    | Some x when x = Vertical || x = TopLeftCorner || x = TopRightCorner -> true
    | _ -> false

let belowConnected grid (x, y) =
    let below = getTrace grid (x + 1, y)

    match below with
    | Some x when x = Vertical || x = BottomLeftCorner || x = BottomRightCorner -> true
    | _ -> false


let rightConnected grid (x, y) =
    let right = getTrace grid (x, y + 1)

    match right with
    | Some x when x = Horizontal || x = TopRightCorner || x = BottomRightCorner -> true
    | _ -> false

let leftConnected grid (x, y) =
    let left = getTrace grid (x, y - 1)

    match left with
    | Some x when x = Horizontal || x = TopLeftCorner || x = BottomLeftCorner -> true
    | _ -> false


let options grid (x, y) =

    let RO = rightOpen grid (x, y)
    let BO = belowOpen grid (x, y)
    let LO = leftOpen grid (x, y)
    let AO = aboveOpen grid (x, y)

    let RC = rightConnected grid (x, y)
    let BC = belowConnected grid (x, y)
    let LC = leftConnected grid (x, y)
    let AC = aboveConnected grid (x, y)


    // check for existing connections first, which give us definite solutions
    if AC && BC then
        [ Vertical ]
    elif RC && LC then
        [ Horizontal ]
    elif AC && LC then
        [ BottomRightCorner ]
    elif AC && RC then
        [ BottomLeftCorner ]
    elif BC && LC then
        [ TopRightCorner ]
    elif BC && RC then
        [ TopLeftCorner ]
    // finally, return list of options which are less definite
    else

        [ TopLeftCorner
          TopRightCorner
          BottomLeftCorner
          BottomRightCorner
          Vertical
          Horizontal ]
        |> List.filter (fun t ->
            match t with
            // TL works if Right and Below are open
            | TopLeftCorner when RO && BO -> true
            | TopLeftCorner -> false

            // TR works if Left and Below are open
            | TopRightCorner when LO && BO -> true
            | TopRightCorner -> false

            // BL works if Right and Above are open
            | BottomLeftCorner when RO && AO -> true
            | BottomLeftCorner -> false

            // BR works if Left and Above are open
            | BottomRightCorner when LO && AO -> true
            | BottomRightCorner -> false

            // Vertical works if Above and Below are open
            | Vertical when BO && AO -> true
            | Vertical -> false


            // Horizontal works if Left and Right are open
            | Horizontal when LO && RO -> true
            | Horizontal -> false

            // catch all
            | _ -> false)

let updateCell grid (x, y) =
    let curr = grid |> List.item x |> List.item y

    let next =
        match curr with
        | Damaged ->
            match options grid (x, y) with
            // if there's only one option, we take it
            | [ t ] -> t
            | _ -> Damaged
        | x -> x

    next, next <> curr


let positionFactor x y = 1L + int64 x + 1000L * int64 y

let cost tile (x, y) =
    let c =
        match tile with
        | Vertical -> 2L
        | Horizontal -> 3L
        | TopLeftCorner -> 5L
        | TopRightCorner -> 7L
        | BottomLeftCorner -> 11L
        | BottomRightCorner -> 13L
        | _ -> 0L

    c * positionFactor x y

let partOne grid =
    let pass grid =
        let mutable changed = false

        grid
        |> List.mapi (fun i row ->
            row
            |> List.mapi (fun j cell ->
                let next, updated = updateCell grid (i, j)

                if not changed && updated then
                    changed <- true

                next)),
        changed

    let rec loop g complete =
        if complete then
            g
        else
            let g', updated = pass g
            loop g' (not updated)

    let result = loop grid false

    result
    |> List.indexed
    |> List.map (fun (i, row) -> i, row |> List.indexed)
    |> List.fold (fun sum (i, row) -> row |> List.fold (fun acc (j, cell) -> acc + cost cell (i, j)) sum) 0L

partOne parsed |> printfn "Part one: %A"
