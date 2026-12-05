package main

import (
	"fmt"
	"math"
	"strconv"
	"strings"

	"github.com/leow93/advent-of-code/2024/input"
)

type presser interface {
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
			b.WriteRune(r.to)
		} else {
			b.WriteRune(x)
		}
	}
	return b.String()
}

func parseInput(input []string) []presser {
	result := make([]presser, 0, len(input))
	return result
}

func partOne(data any) int {
	return 1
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
