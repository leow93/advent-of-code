package main

import (
	"fmt"
	"math"
	"strconv"
	"strings"

	"github.com/leow93/advent-of-code/2024/input"
)

type button interface {
	press(input string) string
}

type appender struct {
	value string
}

func (a appender) press(input string) string {
	if input == "0" {
		return a.value
	}
	return input + a.value
}

type multiplier struct {
	value int
}

func (m multiplier) press(input string) string {
	x, err := strconv.Atoi(input)
	if err != nil {
		return "-"
	}
	return strconv.Itoa(x * m.value)
}

type divider struct {
	value int
}

func (d divider) press(input string) string {
	x, err := strconv.Atoi(input)
	if err != nil {
		return "-"
	}
	return strconv.Itoa(int(math.Floor(float64(x) / float64(d.value))))
}

type replacer struct {
	from rune
	to   rune
}

func (r replacer) press(input string) string {
	b := strings.Builder{}
	for _, x := range input {
		if x == r.from {
			b.WriteRune(r.to)
		} else {
			b.WriteRune(x)
		}
	}
	return b.String()
}

func (r replacer) String() string {
	return fmt.Sprintf("{from=%s, to=%s}", string(r.from), string(r.to))
}

type oct struct{}

func (oct) press(input string) string {
	x, _ := strconv.Atoi(input)
	return strconv.FormatInt(int64(x), 8)
}

type bksp struct{}

func (bksp) press(input string) string {
	if len(input) == 1 {
		return "0"
	}
	return input[0 : len(input)-1]
}

func parseButton(str string) button {
	if str == "[oct]" {
		return oct{}
	}

	if str == "[bksp]" {
		return bksp{}
	}

	spec := strings.ReplaceAll(strings.ReplaceAll(str, "[", ""), "]", "")
	if spec[0] == '*' {
		x, _ := strconv.Atoi(spec[1:])
		return multiplier{x}
	}
	if spec[0] == '/' {
		x, _ := strconv.Atoi(spec[1:])
		return divider{x}
	}

	parts := strings.Split(spec, "->")
	if len(parts) == 2 {
		return replacer{from: rune(parts[0][0]), to: rune(parts[1][0])}
	}

	return appender{
		parts[0],
	}
}

func parseInput(input []string) []button {
	result := make([]button, 0, len(input))
	for _, line := range input {
		for _, str := range strings.Split(line, " ") {
			btn := parseButton(str)
			result = append(result, btn)
		}
	}
	return result
}

func permutationsUpTo3[T any](items []T) [][]T {
	n := len(items)
	var result [][]T

	for i := range n {
		result = append(result, []T{items[i]})
		for j := range n {
			result = append(result, []T{items[i], items[j]})
			for k := range n {
				result = append(result, []T{items[i], items[j], items[k]})
			}
		}
	}
	return result
}

func run(bs []button) string {
	result := "0"
	for _, b := range bs {
		result = b.press(result)
	}
	return result
}

func partOne(buttons []button) int {
	nums := make(map[int]struct{})
	for _, btns := range permutationsUpTo3(buttons) {
		s := run(btns)
		x, _ := strconv.Atoi(s)
		nums[x] = struct{}{}
	}
	result := 0
	for k := range nums {
		result += k
	}
	return result
}

func partTwo(buttons []button) int {
	//nums := make(map[int]struct{})
	q := []string{"0"}

	seen := make(map[string]struct{})

	for len(q) > 0 {
		var x string
		x, q = q[0], q[1:]

		seen[x] = struct{}{}

		for _, b := range buttons {
			next := b.press(x)
			if len(next) > 4 {
				continue
			}

			if _, ok := seen[next]; ok {
				continue
			}
			q = append(q, next)
		}
	}

	result := 0
	for k := range seen {
		x, _ := strconv.Atoi(k)
		result += x
	}
	return result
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
