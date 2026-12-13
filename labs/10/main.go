package main

import (
	"bufio"
	"errors"
	"fmt"
	"os"
	"strconv"
	"strings"
)

type Student struct {
	ID          int
	Name, Group string
	Grades      []int
}

var students []Student
var indexByID = map[int]int{}
var thresholds = [5]int{0, 50, 70, 85, 95}
var levels = [5]string{"Неудовлетворительно", "Удовлетворительно", "Хорошо", "Отлично", "Превосходно"}

// Средний балл равен сумме оценок, делённой на их количество.
func CalculateAverage(grades []int) float64 {
	if len(grades) == 0 {
		return 0
	}
	sum := 0
	for _, grade := range grades {
		sum = sum + grade
	}
	return float64(sum) / float64(len(grades))
}

func FindStudent(id int) (*Student, error) {
	index, success := indexByID[id]
	if !success {
		return nil, errors.New("студент не найден")
	}
	return &students[index], nil
}

func AddGrade(student *Student, grade int) error {
	if grade < 0 || grade > 100 {
		return errors.New("оценка должна быть от 0 до 100")
	}
	student.Grades = append(student.Grades, grade)
	return nil
}

// Указатель позволяет изменить оценку исходного студента.
func UpdateGrade(student *Student, index, grade int) error {
	if index < 0 || index >= len(student.Grades) {
		return errors.New("оценка не найдена")
	}
	if grade < 0 || grade > 100 {
		return errors.New("оценка должна быть от 0 до 100")
	}
	student.Grades[index] = grade
	return nil
}

func level(average float64) string {
	result := levels[0]
	for index, threshold := range thresholds {
		if average >= float64(threshold) {
			result = levels[index]
		}
	}
	return result
}

func show(student Student) {
	average := CalculateAverage(student.Grades)
	fmt.Printf("ID: %d | %s | %s | Оценки: %v | Средний: %.2f | %s\n", student.ID, student.Name, student.Group, student.Grades, average, level(average))
}

var input = bufio.NewScanner(os.Stdin)

func read(prompt string) string {
	fmt.Print(prompt)
	if !input.Scan() {
		return "0"
	}
	return strings.TrimSpace(input.Text())
}

func number(prompt string) (int, error) {
	return strconv.Atoi(read(prompt))
}

func main() {
	for {
		fmt.Println("")
		fmt.Println("1. Добавить студента")
		fmt.Println("2. Добавить оценку")
		fmt.Println("3. Показать всех")
		fmt.Println("4. Найти студента")
		fmt.Println("5. Изменить оценку")
		fmt.Println("6. Статистика")
		fmt.Println("0. Выход")
		choice := read("Действие: ")
		switch choice {
		case "1":
			id, inputError := number("ID: ")
			if inputError != nil {
				fmt.Println("Неверный ID")
				continue
			}
			if _, success := indexByID[id]; success {
				fmt.Println("ID уже существует")
				continue
			}
			name := read("Имя: ")
			group := read("Группа: ")
			if name == "" || group == "" {
				fmt.Println("Имя и группа обязательны")
				continue
			}
			indexByID[id] = len(students)
			students = append(students, Student{ID: id, Name: name, Group: group})
			fmt.Println("Студент добавлен")
		case "2", "4", "5":
			id, inputError := number("ID: ")
			if inputError != nil {
				fmt.Println("Неверный ID")
				continue
			}
			student, inputError := FindStudent(id)
			if inputError != nil {
				fmt.Println(inputError)
				continue
			}
			if choice == "4" {
				show(*student)
				continue
			}
			if choice == "2" {
				grade, operationError := number("Оценка: ")
				if operationError != nil {
					fmt.Println("Неверная оценка")
					continue
				}
				if operationError = AddGrade(student, grade); operationError != nil {
					fmt.Println(operationError)
				} else {
					fmt.Println("Оценка добавлена")
				}
				continue
			}
			index, operationError := number("Номер оценки (начиная с 1): ")
			if operationError != nil {
				fmt.Println("Неверный номер")
				continue
			}
			grade, operationError := number("Новая оценка: ")
			if operationError != nil {
				fmt.Println("Неверная оценка")
				continue
			}
			if operationError = UpdateGrade(student, index-1, grade); operationError != nil {
				fmt.Println(operationError)
			} else {
				fmt.Println("Оценка изменена")
			}
		case "3":
			if len(students) == 0 {
				fmt.Println("Студентов нет")
			}
			for _, student := range students {
				show(student)
			}
		case "6":
			counts := map[string]int{}
			total := 0.0
			low := 0
			var best *Student
			for index := range students {
				student := &students[index]
				average := CalculateAverage(student.Grades)
				counts[student.Group] = counts[student.Group] + 1
				total = total + average
				if average < 50 {
					low = low + 1
				}
				if best == nil || average > CalculateAverage(best.Grades) {
					best = student
				}
			}
			fmt.Printf("Всего студентов: %d\n", len(students))
			if len(students) > 0 {
				fmt.Printf("Средний балл: %.2f\nЛучший: %s\n", total/float64(len(students)), best.Name)
			}
			fmt.Printf("Низкая успеваемость: %d\n", low)
			for group, count := range counts {
				fmt.Printf("%s: %d\n", group, count)
			}
		case "0":
			return
		default:
			fmt.Println("Неизвестный пункт")
		}
	}
}
