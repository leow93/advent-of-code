#load "../../utils/Utils.fsx"

open Utils

let parseInstructions (lines: string array) =
    lines
    |> List.ofArray
    |> List.choose (fun line ->
        let parts = Strings.split "-" line |> List.ofArray

        match parts with
        | [ id; cs ] -> (id, cs |> Strings.split "," |> List.ofArray) |> Some
        | _ -> None)
    |> Map.ofList

let buildGrid (instructions: Map<string, list<string>>) : Map<string, list<string>> =
    let addEdge fromNode toNode grid =
        grid
        |> Map.change fromNode (function
            | Some neighbors when List.contains toNode neighbors -> Some neighbors
            | Some neighbors -> Some(toNode :: neighbors)
            | None -> Some [ toNode ])

    instructions
    |> Map.fold
        (fun grid node neighbours ->
            // Preserve nodes that have an empty neighbor list
            let gridWithNode = grid |> Map.change node (Option.orElse (Some []))

            neighbours
            |> List.fold (fun acc neighbour -> acc |> addEdge node neighbour |> addEdge neighbour node) gridWithNode)
        Map.empty

let distance grid start finish =
    let rec inner (q: list<string * int>) (visited: Set<string>) (m: int) =
        match q with
        | x :: xs when visited |> Set.contains (fst x) -> inner xs visited m
        | x :: xs ->
            let k, dist = x
            let visited' = visited |> Set.add k

            if k = finish then
                inner xs visited' (min m dist)
            else
                let next = grid |> Map.tryFind k

                match next with
                | None -> inner xs visited' m
                | Some nodes ->
                    let q' = List.append xs (nodes |> List.map (fun id -> id, dist + 1))
                    inner q' visited' m

        | [] -> m

    inner [ (start, 0) ] Set.empty System.Int32.MaxValue

// partOne relies on calculating distance from corners to candidate middle nodes.
// First we find all corners.
// Then we find the non-corner node whose distance to each corner is the same.
let partOne ins =
    let grid = buildGrid ins
    let corners, nonCorners = grid |> Map.partition (fun _ v -> v |> List.length = 2)
    let cornerKeys = corners |> Map.keys |> List.ofSeq

    let ds =
        nonCorners
        // get unique distances to each corner for each non-corner element
        |> Map.map (fun k _ -> cornerKeys |> List.map (fun c -> distance grid k c) |> Set.ofList)

    // centre point will have only one unique distance to the corners
    ds |> Map.findKey (fun k v -> v.Count = 1)

let distancesFrom grid start =
    let rec inner frontier (dists: Map<string, int>) d =
        match frontier with
        | [] -> dists
        | _ ->
            let next =
                frontier
                |> List.collect (fun k -> grid |> Map.find k)
                |> List.distinct
                |> List.filter (fun k -> dists |> Map.containsKey k |> not)

            let dists' = next |> List.fold (fun acc k -> acc |> Map.add k (d + 1)) dists
            inner next dists' (d + 1)

    inner [ start ] (Map.ofList [ start, 0 ]) 0


let partTwo x = x

let input = Input.readLines ()
input |> parseInstructions |> partOne |> printfn "Part 1: %A"


input
|> parseInstructions
|> buildGrid
|> fun g -> distancesFrom g "4" |> printf "%A"
