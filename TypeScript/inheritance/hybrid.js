// Hybrid Inheritance
// Demonstrated using class inheritance + interface implementation
class Person {
    name;
    age;
    constructor(name, age) {
        this.name = name;
        this.age = age;
    }
    displayDetails() {
        console.log(`Name: ${this.name}`);
        console.log(`Age: ${this.age}`);
    }
}
class Student extends Person {
    rollNo;
    constructor(name, age, rollNo) {
        super(name, age);
        this.rollNo = rollNo;
    }
    attendClass() {
        console.log(`${this.name} is attending class.`);
    }
}
class Teacher extends Person {
    subject;
    constructor(name, age, subject) {
        super(name, age);
        this.subject = subject;
    }
    teach() {
        console.log(`${this.name} is teaching ${this.subject}.`);
    }
}
class ResearchStudent extends Student {
    researchTopic;
    subject;
    constructor(name, age, rollNo, subject, researchTopic) {
        super(name, age, rollNo);
        this.subject = subject;
        this.researchTopic = researchTopic;
    }
    teach() {
        console.log(`${this.name} is teaching ${this.subject}.`);
    }
    conductResearch() {
        console.log(`${this.name} is conducting research.`);
    }
    submitThesis() {
        console.log(`${this.name} submitted thesis on ${this.researchTopic}.`);
    }
}
const researcher = new ResearchStudent("Phani", 21, 101, "Artificial Intelligence", "Generative AI");
researcher.displayDetails();
console.log(`Roll No: ${researcher.rollNo}`);
console.log(`Subject: ${researcher.subject}`);
console.log(`Research Topic: ${researcher.researchTopic}`);
researcher.attendClass();
researcher.teach();
researcher.conductResearch();
researcher.submitThesis();
export {};
