// Parent Interface
interface Employee {
    id: number;
    name: string;
    salary: number;

    displayDetails(): void;
    calculateSalary(): number;
}


// Developer Interface
interface Developer extends Employee {
    writeCode(): void;
    debugCode(): void;
}


// Test Interface
interface Test extends Employee {
    manualTesting(): void;
    findBugs(): void;
}


// Senior Developer Interface
interface SeniorDeveloper extends Developer {
    reviewCode(): void;
    designSystem(): void;
}


// Automation Tester Interface
interface AutomationTester extends Test {
    writeTestScript(): void;
    executeScript(): void;
}


// Only ProjectLead is a Class
class ProjectLead implements SeniorDeveloper, AutomationTester {

    id: number;
    name: string;
    salary: number;

    constructor(id: number, name: string, salary: number) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }


    // Employee methods
    displayDetails(): void {
        console.log("ID:", this.id);
        console.log("Name:", this.name);
        console.log("Salary:", this.salary);
    }

    calculateSalary(): number {
        return this.salary;
    }


    // Developer methods
    writeCode(): void {
        console.log("Writing code...");
    }

    debugCode(): void {
        console.log("Debugging code...");
    }


    // SeniorDeveloper methods
    reviewCode(): void {
        console.log("Reviewing code...");
    }

    designSystem(): void {
        console.log("Designing system...");
    }


    // Test methods
    manualTesting(): void {
        console.log("Performing manual testing...");
    }

    findBugs(): void {
        console.log("Finding bugs...");
    }


    // AutomationTester methods
    writeTestScript(): void {
        console.log("Writing test script...");
    }

    executeScript(): void {
        console.log("Executing test script...");
    }


    // ProjectLead methods from the diagram
    assignTasks(): void {
        console.log("Assigning tasks...");
    }

    monitorProject(): void {
        console.log("Monitoring project...");
    }

    generateReport(): void {
        console.log("Generating project report...");
    }
}


// Create ProjectLead object
const projectLead = new ProjectLead(
    101,
    "Phani Kumar",
    75000
);


// Display details
projectLead.displayDetails();

console.log("Salary:", projectLead.calculateSalary());


// Developer functionality
projectLead.writeCode();
projectLead.debugCode();


// Senior Developer functionality
projectLead.reviewCode();
projectLead.designSystem();


// Testing functionality
projectLead.manualTesting();
projectLead.findBugs();


// Automation Testing functionality
projectLead.writeTestScript();
projectLead.executeScript();


// Project Lead functionality
projectLead.assignTasks();
projectLead.monitorProject();
projectLead.generateReport();
