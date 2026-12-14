"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.ShoppingUtils = void 0;
var ShoppingUtils;
(function (ShoppingUtils) {
    function calculateDiscount(amount, discountPercentage) {
        const discount = amount * discountPercentage / 100;
        return amount - discount;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function calculateTotal(price, quantity) {
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function generateOrderId() {
        return "ORD-" + Math.floor(Math.random() * 100000);
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (exports.ShoppingUtils = ShoppingUtils = {}));
