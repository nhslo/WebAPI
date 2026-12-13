package main

import (
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"strconv"
	"strings"
	"sync"
)

type Course struct {
	ID                          int
	Title, Category, Instructor string
	Duration                    int
}

var courses = []Course{

	{ID: 1, Title: "Основы Go", Category: "Programming", Instructor: "Иванов И.И.", Duration: 48},

	{ID: 2, Title: "ASP.NET Core Web API", Category: "Backend", Instructor: "Петров П.П.", Duration: 64},

	{ID: 3, Title: "Базы данных", Category: "Database", Instructor: "Сидорова А.А.", Duration: 48},

	{ID: 4, Title: "Разработка REST API", Category: "Backend", Instructor: "Иванов И.И.", Duration: 32},

	{ID: 5, Title: "Алгоритмы и структуры данных", Category: "Programming", Instructor: "Смирнов С.С.", Duration: 64},
}
var nextID = 5
var mutex sync.Mutex

func find(id int) int {
	for index, course := range courses {
		if course.ID == id {
			return index
		}
	}
	return -1
}

func add(course Course) Course {
	nextID = nextID + 1
	course.ID = nextID
	courses = append(courses, course)
	return course
}

func remove(index int) {
	courses = append(courses[:index], courses[index+1:]...)
}

func send(responseWriter http.ResponseWriter, status int, value any) {
	responseWriter.Header().Set("Content-Type", "application/json; charset=utf-8")
	responseWriter.WriteHeader(status)
	json.NewEncoder(responseWriter).Encode(value)
}

func home(responseWriter http.ResponseWriter, request *http.Request) {
	if request.URL.Path != "/" {
		http.NotFound(responseWriter, request)
		return
	}
	fmt.Fprintln(responseWriter, "University Course Catalog: /courses, /courses/{id}, /courses/category/{category}, /about")
}

func about(responseWriter http.ResponseWriter, request *http.Request) {
	fmt.Fprintln(responseWriter, "Каталог университетских курсов")
}

// Получаем список курсов с учётом параметра minDuration.
func list(responseWriter http.ResponseWriter, request *http.Request) {
	min := 0
	if value := request.URL.Query().Get("minDuration"); value != "" {
		duration, operationError := strconv.Atoi(value)
		if operationError != nil || duration < 0 {
			http.Error(responseWriter, "Invalid duration", 400)
			return
		}
		min = duration
	}
	mutex.Lock()
	defer mutex.Unlock()
	result := []Course{}
	for _, course := range courses {
		if course.Duration >= min {
			result = append(result, course)
		}
	}
	send(responseWriter, 200, result)
}

func get(responseWriter http.ResponseWriter, request *http.Request) {
	id, operationError := strconv.Atoi(request.PathValue("id"))
	if operationError != nil {
		http.Error(responseWriter, "Invalid ID", 400)
		return
	}
	mutex.Lock()
	defer mutex.Unlock()
	index := find(id)
	if index < 0 {
		http.NotFound(responseWriter, request)
		return
	}
	send(responseWriter, 200, courses[index])
}

func category(responseWriter http.ResponseWriter, request *http.Request) {
	mutex.Lock()
	defer mutex.Unlock()
	result := []Course{}
	for _, course := range courses {
		if strings.EqualFold(course.Category, request.PathValue("category")) {
			result = append(result, course)
		}
	}
	send(responseWriter, 200, result)
}

// Читаем JSON и добавляем курс в список.
func create(responseWriter http.ResponseWriter, request *http.Request) {
	var course Course
	if json.NewDecoder(request.Body).Decode(&course) != nil || strings.TrimSpace(course.Title) == "" || strings.TrimSpace(course.Category) == "" || strings.TrimSpace(course.Instructor) == "" || course.Duration <= 0 {
		http.Error(responseWriter, "Invalid course", 400)
		return
	}
	mutex.Lock()
	defer mutex.Unlock()
	send(responseWriter, 201, add(course))
}

func deleteCourse(responseWriter http.ResponseWriter, request *http.Request) {
	id, operationError := strconv.Atoi(request.PathValue("id"))
	if operationError != nil {
		http.Error(responseWriter, "Invalid ID", 400)
		return
	}
	mutex.Lock()
	defer mutex.Unlock()
	index := find(id)
	if index < 0 {
		http.NotFound(responseWriter, request)
		return
	}
	remove(index)
	responseWriter.WriteHeader(204)
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /", home)
	mux.HandleFunc("GET /about", about)
	mux.HandleFunc("GET /courses", list)
	mux.HandleFunc("GET /courses/{id}", get)
	mux.HandleFunc("GET /courses/category/{category}", category)
	mux.HandleFunc("POST /courses", create)
	mux.HandleFunc("DELETE /courses/{id}", deleteCourse)
	log.Println("http://localhost:8080")
	log.Fatal(http.ListenAndServe(":8080", mux))
}
