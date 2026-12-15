"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class Department {
    constructor(departmentId, departmentName) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
    }
    displayDepartment() {
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
    }
}
exports.default = Department;
