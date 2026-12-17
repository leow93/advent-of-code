package main

import (
	"errors"
	"fmt"
	"regexp"

	"github.com/leow93/advent-of-code/2024/input"
)

type Conditional string

const (
	Gt Conditional = ">"
	Lt Conditional = "<"
)

type Condition struct {
	Conditional Conditional
	Value       int64
}

func (c Condition) Evaluate(x int64) bool {
	switch c.Conditional {
	case Gt:
		return x > c.Value
	case Lt:
		return x < c.Value
	default:
		return false
	}
}

type Operator string

const (
	Add Operator = "+"
	Sub Operator = "-"
)

type AddInstruction struct {
	Value int64
}

type Instruction struct {
	Value     int64
	Operator  Operator
	Condition *Condition
}

func (i Instruction) result(x int64) int64 {
	switch i.Operator {
	case Add:
		return x + i.Value
	case Sub:
		return i.Value - x
	default:
		return 0
	}
}

func (i Instruction) Evaluate(x int64) int64 {
	if i.Condition == nil {
		return i.result(x)
	}

	if i.Condition.Evaluate(x) {
		return i.result(x)
	}

	return x
}

func (i Instruction) String() string {
	result := fmt.Sprintf("%s %d", i.Operator, i.Value)
	if i.Condition != nil {
		result += fmt.Sprintf(" if %s %d", i.Condition.Conditional, i.Condition.Value)
	}

	return result
}

func parseLine(line string) (Instruction, error) {
	// Groups: 1 = add value, 2 = subtract-from value, 3 = conditional, 4 = condition value
	reg := regexp.MustCompile(`^\s*acc = (?:acc \+ (-?\d+)|(-?\d+) - acc)(?: if acc ([<>]) (-?\d+))?\s*$`)

	matches := reg.FindStringSubmatch(line)
	if matches == nil {
		return Instruction{}, errors.New("unrecognised instruction: " + line)
	}

	var in Instruction
	raw := matches[1]
	in.Operator = Add
	if raw == "" {
		raw = matches[2]
		in.Operator = Sub
	}
	if _, err := fmt.Sscan(raw, &in.Value); err != nil {
		return Instruction{}, err
	}

	if matches[3] != "" {
		cond := Condition{Conditional: Conditional(matches[3])}
		if _, err := fmt.Sscan(matches[4], &cond.Value); err != nil {
			return Instruction{}, err
		}
		in.Condition = &cond
	}

	return in, nil
}

func parseInput(lines []string) []Instruction {
	result := make([]Instruction, 0, len(lines))
	for _, line := range lines {
		in, err := parseLine(line)
		if err != nil {
			continue
		}
		result = append(result, in)
	}

	return result
}

func partOne(instructions []Instruction) int64 {
	result := int64(2026)
	for _, ins := range instructions {
		result = ins.Evaluate(result)
	}
	return result
}

func partTwo(instructions []Instruction) int64 {
	return 1
}

func main() {
	i, err := input.FromStdin()
	if err != nil {
		panic(err)
	}
	data := parseInput(i)

	fmt.Printf("Part I: %d\n", partOne(data))
}
