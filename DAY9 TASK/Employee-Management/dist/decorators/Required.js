"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Required = Required;
function Required(target, propertyKey) {
    const storageKey = Symbol(String(propertyKey));
    console.log("Required Decorator Applied:", String(propertyKey));
    Object.defineProperty(target, propertyKey, {
        get: function () {
            return this[storageKey];
        },
        set: function (value) {
            if (value === undefined ||
                value === null ||
                (typeof value === "string" && value.trim() === "")) {
                throw new Error(`${String(propertyKey)} is required!`);
            }
            this[storageKey] = value;
        },
        enumerable: true,
        configurable: true
    });
}
