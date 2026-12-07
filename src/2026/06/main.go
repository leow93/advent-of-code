package main

import (
	"fmt"
	"math"
	"strings"

	"github.com/leow93/advent-of-code/2024/input"
)

type graph map[string][]string

func parseInput(lines []string) graph {
	graph := make(map[string][]string)
	for _, line := range lines {
		parts := strings.Split(line, "-")
		parent, children := parts[0], strings.Split(parts[1], ",")
		for _, c := range children {
			graph[c] = append(graph[c], parent)
			graph[parent] = append(graph[parent], c)
		}
	}

	return graph
}

func partitionCorners(g graph) (corners []string, nonCorners []string) {
	for k, v := range g {
		if len(v) == 2 {
			corners = append(corners, k)
		} else {
			nonCorners = append(nonCorners, k)
		}
	}
	return
}

func distance(g graph, start, end string) int {
	type node struct {
		id   string
		dist int
	}

	q := []node{{start, 0}}
	m := math.MaxInt32
	visited := make(map[string]struct{})
	for len(q) > 0 {
		var curr node
		curr, q = q[0], q[1:]

		if _, ok := visited[curr.id]; ok {
			continue
		}
		visited[curr.id] = struct{}{}

		if curr.id == end {
			m = min(m, curr.dist)
			continue
		}
		next := g[curr.id]
		for _, n := range next {
			q = append(q, node{n, curr.dist + 1})
		}
	}

	return m
}

func partOne(g graph) string {
	corners, nonCorners := partitionCorners(g)
	// map of nodes to set of distances
	nonCornerDistances := make(map[string]map[int]struct{})
	for _, x := range nonCorners {
		distances := make(map[int]struct{})
		for _, c := range corners {
			distances[distance(g, x, c)] = struct{}{}
		}
		nonCornerDistances[x] = distances
	}

	for k, v := range nonCornerDistances {
		if len(v) == 1 {
			return k
		}
	}

	return "unknown"
}

func main() {
	i, err := input.FromStdin()
	if err != nil {
		panic(err)
	}
	data := parseInput(i)

	fmt.Printf("Part I: %s\n", partOne(data))
}
