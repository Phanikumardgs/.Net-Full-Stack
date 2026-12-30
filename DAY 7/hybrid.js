"use strict";
// Only ProjectLead is a Class
class ProjectLead {
    id;
    name;
    salary;
    constructor(id, name, salary) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    // Employee methods
    displayDetails() {
        console.log("ID:", this.id);
        console.log("Name:", this.name);
        console.log("Salary:", this.salary);
    }
    calculateSalary() {
        return this.salary;
    }
    // Developer methods
    writeCode() {
        console.log("Writing code...");
    }
    debugCode() {
        console.log("Debugging code...");
    }
    // SeniorDeveloper methods
    reviewCode() {
        console.log("Reviewing code...");
    }
    designSystem() {
        console.log("Designing system...");
    }
    // Test methods
    manualTesting() {
        console.log("Performing manual testing...");
    }
    findBugs() {
        console.log("Finding bugs...");
    }
    // AutomationTester methods
    writeTestScript() {
        console.log("Writing test script...");
    }
    executeScript() {
        console.log("Executing test script...");
    }
    // ProjectLead methods from the diagram
    assignTasks() {
        console.log("Assigning tasks...");
    }
    monitorProject() {
        console.log("Monitoring project...");
    }
    generateReport() {
        console.log("Generating project report...");
    }
}
// Create ProjectLead object
const projectLead = new ProjectLead(101, "Phani Kumar", 75000);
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
