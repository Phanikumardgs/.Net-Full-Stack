// Multilevel Inheritance
class Person {
    name;
    age;
    constructor(name, age) {
        this.name = name;
        this.age = age;
    }
    displayPerson() {
        console.log(`Name: ${this.name}`);
        console.log(`Age: ${this.age}`);
    }
}
class Student extends Person {
    rollNo;
    course;
    constructor(name, age, rollNo, course) {
        super(name, age);
        this.rollNo = rollNo;
        this.course = course;
    }
    attendClass() {
        console.log(`${this.name} is attending class.`);
    }
}
class GraduateStudent extends Student {
    researchTopic;
    constructor(name, age, rollNo, course, researchTopic) {
        super(name, age, rollNo, course);
        this.researchTopic = researchTopic;
    }
    submitThesis() {
        console.log(`${this.name} submitted thesis on ${this.researchTopic}.`);
    }
    publishPaper() {
        console.log(`${this.name} published a research paper.`);
    }
}
const graduateStudent = new GraduateStudent("Phani", 21, 101, "Computer Science", "Generative AI");
graduateStudent.displayPerson();
console.log(`Roll No: ${graduateStudent.rollNo}`);
console.log(`Course: ${graduateStudent.course}`);
console.log(`Research Topic: ${graduateStudent.researchTopic}`);
graduateStudent.attendClass();
graduateStudent.submitThesis();
graduateStudent.publishPaper();
export {};
