package main

import (
	"fmt"
	"math"
	"slices"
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
			fmt.Println("REPLACING", string(r.from), string(r.to))
			b.WriteRune(r.to)
		} else {
			b.WriteRune(x)
		}
	}
	return b.String()
}

type oct struct {
	value int
}

func toOctal(x int) string {
	t := x / 8
	r := x % 8
	parts := make([]int, 1)
	parts[0] = r

	for {
		r = t % 8
		t /= 8
		if t != 0 {
			parts = append(parts, r)
		} else {
			break
		}
	}

	b := strings.Builder{}
	for _, p := range slices.Backward(parts) {
		b.WriteString(strconv.Itoa(p))
	}

	return b.String()
}

func (oct) press(input string) string {
	x, _ := strconv.Atoi(input)
	return toOctal(x)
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
		fmt.Println("got a mult", x)
		return multiplier{x}
	}
	if spec[0] == '/' {
		x, _ := strconv.Atoi(spec[1:])
		fmt.Println("got a div", x)
		return divider{x}
	}

	parts := strings.Split(spec, "->")
	if len(parts) == 2 {
		fmt.Println("got a replacer", parts, parts[0][0], parts[1][0])
		return replacer{from: rune(parts[0][0]), to: rune(parts[1][0])}
	}
	fmt.Println("got an appender", parts[0])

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

func permutations[T any](elements []T, n int) [][]T {
	var result [][]T
	used := make([]bool, len(elements))
	current := make([]T, 0, n)

	var backtrack func()

	backtrack = func() {
		if len(current) > 0 {
			seq := make([]T, len(current))
			copy(seq, current)
			result = append(result, seq)
		}

		if len(current) == n {
			return
		}

		for i, v := range elements {
			if used[i] {
				continue
			}

			used[i] = true
			current = append(current, v)

			backtrack()

			current = current[:len(current)-1]
			used[i] = false
		}
	}

	backtrack()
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
	perms := permutations(buttons, 3)
	fmt.Println(perms)
	result := 0
	for _, btns := range permutations(buttons, 3) {
		s := run(btns)
		x, _ := strconv.Atoi(s)
		fmt.Println(s, x)
		result += x
	}

	return result
}

func partTwo(data any) int {
	return 1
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
