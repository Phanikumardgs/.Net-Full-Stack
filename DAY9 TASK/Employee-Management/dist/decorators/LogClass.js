"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.LogClass = LogClass;
function LogClass(target) {
    console.log("================================");
    console.log("Class Decorator Executed!");
    console.log("Decorated Class Name:", target.name);
    console.log("================================");
}
