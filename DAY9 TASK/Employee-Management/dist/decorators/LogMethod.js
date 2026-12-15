"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.LogMethod = LogMethod;
function LogMethod(target, propertyKey, descriptor) {
    const originalMethod = descriptor.value;
    descriptor.value = function (...args) {
        console.log("\nMethod Decorator Executed!");
        console.log("Method Name:", propertyKey);
        console.log("Method is running...");
        return originalMethod.apply(this, args);
    };
}
