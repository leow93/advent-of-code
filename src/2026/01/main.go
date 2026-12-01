package main

import (
	"fmt"
	"slices"
	"strconv"

	"github.com/leow93/advent-of-code/2024/input"
)

func parseInput(input []string) []int {
	result := make([]int, 0, len(input))
	for _, s := range input {
		x, err := strconv.Atoi(s)
		if err != nil {
			continue
		}
		result = append(result, x)
	}
	return result
}

type kv struct {
	key   int
	value int
}

func count(data []int) []kv {
	m := make(map[int]int)
	for _, x := range data {
		m[x]++
	}
	result := make([]kv, 0, len(m))
	for k, v := range m {
		result = append(result, kv{k, v})
	}
	return result
}

func top(bins []kv, n int) []int {
	c := make([]kv, len(bins))
	copy(c, bins)
	slices.SortFunc(c, func(a kv, b kv) int {
		if a.value < b.value {
			return -1
		}
		if a.value > b.value {
			return 1
		}
		return 0
	})

	result := make([]int, 0, n)
	for i := range slices.Backward(c) {
		result = append(result, c[i].key)
		if len(result) == n {
			break
		}
	}
	return result
}

func bottom(bins []kv, n int) []int {
	c := make([]kv, len(bins))
	copy(c, bins)
	slices.SortFunc(c, func(a kv, b kv) int {
		if a.value < b.value {
			return 1
		}
		if a.value > b.value {
			return -1
		}
		return 0
	})

	result := make([]int, 0, n)
	for i := range slices.Backward(c) {
		result = append(result, c[i].key)
		if len(result) == n {
			break
		}
	}
	return result
}

func threeMostCommon(data []int) []int {
	counted := count(data)
	return top(counted, 3)
}

func threeLeastCommon(data []int) []int {
	counted := count(data)
	return bottom(counted, 3)
}

func multiply(data []int) int {
	result := 1
	for _, x := range data {
		result *= x
	}
	return result
}

func partOne(data []int) int {
	xs := threeMostCommon(data)
	return multiply(xs)
}

func partTwo(data []int) int {
	xs := threeLeastCommon(data)
	return multiply(xs)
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
