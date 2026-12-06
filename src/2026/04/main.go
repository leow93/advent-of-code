package main

import (
	"fmt"
	"strings"

	"github.com/leow93/advent-of-code/2024/input"
)

func parseInput(input []string) []string {
	return input
}

func groupIsValid(group []rune) bool {
	set := make(map[rune]struct{})
	for _, r := range group {
		set[r] = struct{}{}
	}

	if len(set) == 1 {
		return true
	}

	if _, ok := set['?']; ok && len(set) == 2 {
		return true
	}

	return false
}

func groupsAreValid(groups [][]rune) bool {
	for _, g := range groups {
		if !groupIsValid(g) {
			return false
		}
	}
	return true
}

func isValid(barcode string, k int) bool {
	if k < 1 {
		return false
	}

	groups := make([][]rune, k)
	for i, r := range barcode {
		g := i % k
		groups[g] = append(groups[g], r)
	}

	return groupsAreValid(groups)
}

func partOne(barcodes []string) int {
	result := 0
	for _, l := range barcodes {
		for i := range 10 {
			if isValid(l, i) {
				result += i
				break
			}
		}
	}
	return result
}

func partTwo(barcodes []string) int {
	b := strings.Builder{}
	for _, bc := range barcodes {
		b.WriteString(bc)
	}
	barcode := b.String()

	i := 1
	for {
		if isValid(barcode, i) {
			return i
		}
		i++
	}
}

func main() {
	i, err := input.FromStdin()
	if err != nil {
		panic(err)
	}
	data := parseInput(i)

	fmt.Printf("Part I: %d\n", partOne(data))
	fmt.Printf("Part II: %d\n", partTwo(data))
}
