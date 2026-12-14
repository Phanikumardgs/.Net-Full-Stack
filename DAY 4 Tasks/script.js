// ======================================================
// JAVASCRIPT FUNDAMENTALS
// Student Information Management Application
// ======================================================


// ======================================================
// 1. JAVASCRIPT TOKENS
// ======================================================

// Identifier
let studentName = "Phani";

// Keyword
// let, const, var, if, else, function are JavaScript keywords.

// Literal
let studentAge = 21;
let collegeName = "Seshadri Rao Gudlavalleru Engineering College";

// Operator
let marks = 85 + 10;

// Separator
let student = {
    name: "Phani",
    age: 21
};

// Comment
// This is a single-line comment.

/*
   This is a
   multi-line comment.
*/

console.log("===== 1. JAVASCRIPT TOKENS =====");

console.log("Identifier:", studentName);
console.log("Keyword: let");
console.log("String Literal:", collegeName);
console.log("Number Literal:", studentAge);
console.log("Operator Example: 85 + 10 =", marks);
console.log("Separator Example:", student);



// ======================================================
// 2. VARIABLES - var, let and const
// ======================================================

console.log("\n===== 2. VARIABLES =====");

// var
var studentCity = "Vijayawada";

console.log("var:", studentCity);

// var can be reassigned
studentCity = "Gudlavalleru";

console.log("var after reassignment:", studentCity);

// var can be redeclared
var studentCity = "Hyderabad";

console.log("var after redeclaration:", studentCity);


// let
let studentCourse = "Computer Science";

console.log("let:", studentCourse);

// let can be reassigned
studentCourse = "Artificial Intelligence";

console.log("let after reassignment:", studentCourse);

// let cannot be redeclared in the same scope
// let studentCourse = "CSE"; // ERROR


// const
const studentCollege = "SRGEC";

console.log("const:", studentCollege);

// const cannot be reassigned
// studentCollege = "JNTUK"; // ERROR

// const cannot be redeclared
// const studentCollege = "ABC"; // ERROR


console.log("var → reassignment allowed");
console.log("var → redeclaration allowed");

console.log("let → reassignment allowed");
console.log("let → redeclaration NOT allowed");

console.log("const → reassignment NOT allowed");
console.log("const → redeclaration NOT allowed");



// ======================================================
// 3. HOISTING
// ======================================================

console.log("\n===== 3. HOISTING =====");


// -----------------------------
// var Hoisting
// -----------------------------

console.log("var before declaration:", hoistedStudent);

var hoistedStudent = "Phani";

console.log("var after declaration:", hoistedStudent);


// -----------------------------
// let Hoisting
// -----------------------------

// let is hoisted but cannot be accessed
// before declaration because of Temporal Dead Zone.

// Uncommenting the following line will produce an error.

// console.log(hoistedAge);

let hoistedAge = 21;

console.log("let after declaration:", hoistedAge);


// -----------------------------
// const Hoisting
// -----------------------------

// const is also hoisted but is in Temporal Dead Zone.

// Uncommenting the following line will produce an error.

// console.log(hoistedCourse);

const hoistedCourse = "Computer Science";

console.log("const after declaration:", hoistedCourse);



// ======================================================
// 4. DATA TYPES
// ======================================================

console.log("\n===== 4. DATA TYPES =====");


// Number
let age = 21;


// String
let name = "Phani";


// Boolean
let isStudent = true;


// Undefined
let phoneNumber;


// Null
let address = null;


// BigInt
let bigNumber = 12345678901234567890n;


// Symbol
let studentId = Symbol("studentId");


// Object
let studentDetails = {
    name: "Phani",
    age: 21,
    course: "CSE"
};


console.log("Number:", age, "| typeof:", typeof age);

console.log("String:", name, "| typeof:", typeof name);

console.log("Boolean:", isStudent, "| typeof:", typeof isStudent);

console.log("Undefined:", phoneNumber, "| typeof:", typeof phoneNumber);

console.log("Null:", address, "| typeof:", typeof address);

console.log("BigInt:", bigNumber, "| typeof:", typeof bigNumber);

console.log("Symbol:", studentId, "| typeof:", typeof studentId);

console.log("Object:", studentDetails, "| typeof:", typeof studentDetails);



// ======================================================
// 5. STUDENT ARRAY
// ======================================================

console.log("\n===== 5. STUDENT ARRAY =====");

let students = [
    "Phani",
    "Rahul",
    "Arjun",
    "Priya",
    "Anjali",
    "Kiran",
    "Sneha",
    "Ravi",
    "Suresh",
    "Divya"
];

console.log("Original Students:", students);



// ======================================================
// push()
// Adds element at the end
// ======================================================

let pushStudents = [...students];

pushStudents.push("Pavan");

console.log("\npush():");
console.log(pushStudents);



// ======================================================
// pop()
// Removes last element
// ======================================================

let popStudents = [...students];

let removedStudent = popStudents.pop();

console.log("\npop():");
console.log("Removed:", removedStudent);
console.log("After pop:", popStudents);



// ======================================================
// shift()
// Removes first element
// ======================================================

let shiftStudents = [...students];

let firstStudent = shiftStudents.shift();

console.log("\nshift():");
console.log("Removed:", firstStudent);
console.log("After shift:", shiftStudents);



// ======================================================
// unshift()
// Adds element at beginning
// ======================================================

let unshiftStudents = [...students];

unshiftStudents.unshift("Karthik");

console.log("\nunshift():");
console.log(unshiftStudents);



// ======================================================
// slice()
// Extracts a portion without changing original array
// ======================================================

let slicedStudents = students.slice(0, 5);

console.log("\nslice():");
console.log("First 5 students:", slicedStudents);
console.log("Original array:", students);



// ======================================================
// splice()
// Adds/removes elements
// ======================================================

let spliceStudents = [...students];

spliceStudents.splice(2, 1, "New Student");

console.log("\nsplice():");
console.log(spliceStudents);



// ======================================================
// indexOf()
// Finds index of an element
// ======================================================

console.log("\nindexOf():");

console.log(
    "Index of Priya:",
    students.indexOf("Priya")
);



// ======================================================
// includes()
// Checks whether element exists
// ======================================================

console.log("\nincludes():");

console.log(
    "Does array include Rahul?",
    students.includes("Rahul")
);

console.log(
    "Does array include John?",
    students.includes("John")
);



// ======================================================
// join()
// Converts array into string
// ======================================================

console.log("\njoin():");

let studentList = students.join(", ");

console.log(studentList);



// ======================================================
// concat()
// Combines arrays
// ======================================================

console.log("\nconcat():");

let newStudents = [
    "Manoj",
    "Varun"
];

let allStudents = students.concat(newStudents);

console.log(allStudents);



// ======================================================
// reverse()
// Reverses array
// ======================================================

let reversedStudents = [...students];

reversedStudents.reverse();

console.log("\nreverse():");

console.log(reversedStudents);



// ======================================================
// sort()
// Sorts array alphabetically
// ======================================================

let sortedStudents = [...students];

sortedStudents.sort();

console.log("\nsort():");

console.log(sortedStudents);



// ======================================================
// forEach()
// Executes function for every element
// ======================================================

console.log("\nforEach():");

students.forEach(function(student, index) {

    console.log(
        "Student " + (index + 1) + ": " + student
    );

});



// ======================================================
// map()
// Creates a new array
// ======================================================

console.log("\nmap():");

let studentNamesUppercase = students.map(function(student) {

    return student.toUpperCase();

});

console.log(studentNamesUppercase);



// ======================================================
// filter()
// Returns elements that satisfy condition
// ======================================================

console.log("\nfilter():");

let filteredStudents = students.filter(function(student) {

    return student.length > 5;

});

console.log(
    "Students with names longer than 5 characters:",
    filteredStudents
);



// ======================================================
// find()
// Returns first matching element
// ======================================================

console.log("\nfind():");

let foundStudent = students.find(function(student) {

    return student.startsWith("A");

});

console.log("First student whose name starts with A:", foundStudent);



// ======================================================
// DISPLAY STUDENT INFORMATION IN HTML
// ======================================================

let studentInfo = document.getElementById("studentInfo");

studentInfo.innerHTML = `
    <p><b>Name:</b> ${name}</p>
    <p><b>Age:</b> ${age}</p>
    <p><b>Course:</b> ${studentDetails.course}</p>
    <p><b>College:</b> ${studentCollege}</p>
    <p><b>Student:</b> ${isStudent}</p>
`;


// Display students in HTML

let studentNamesElement = document.getElementById("studentNames");

studentNamesElement.innerHTML = `
    <ol>
        ${students.map(student => `<li>${student}</li>`).join("")}
    </ol>
`;


console.log("\n===== APPLICATION COMPLETED =====");
