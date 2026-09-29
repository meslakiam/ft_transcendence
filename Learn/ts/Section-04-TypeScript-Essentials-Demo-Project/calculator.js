"use strict";
// data
// init amount
// annual contribution
// expected return
// duration
Object.defineProperty(exports, "__esModule", { value: true });
function calculateInvestment(data) {
    const { initAmout, annualContribution, returnPercent, yearDuration } = data;
    if (initAmout < 0) {
        return `invalid initAmout: ${initAmout}`;
    }
    if (annualContribution <= 0) {
        return `invalid annualContribution: ${annualContribution}`;
    }
    if (returnPercent <= 0) {
        return `invalid percentageReturn: ${returnPercent}`;
    }
    if (yearDuration <= 0) {
        return `invalid yearDuration: ${yearDuration}`;
    }
    let totalAmount = initAmout;
    let totalContribution = 0;
    let totalEarned = 0;
    const res = [];
    for (let i = 1; i <= yearDuration; i++) {
        totalAmount *= 1 + returnPercent;
        totalEarned = totalAmount - totalContribution - initAmout;
        totalContribution += annualContribution;
        totalAmount += annualContribution;
        res.push({
            year: `${i}`,
            totalAmount,
            totalContribution,
            totalEarned
        });
    }
    return res;
}
function printResults(results) {
    if (typeof results === "string") {
        console.log(`results: ${results}`);
        return;
    }
    for (const result of results) {
        console.log(`------------ Year: ${result.year} ------------`);
        console.log(`Total Amount: ${result.totalAmount.toFixed(2)}`);
        console.log(`Total Contribution: ${result.totalContribution.toFixed(2)}`);
        console.log(`Total Earned: ${result.totalEarned.toFixed(2)}`);
    }
}
const data = {
    initAmout: 1000,
    annualContribution: 100,
    returnPercent: 0.08,
    yearDuration: 10
};
const results = calculateInvestment(data);
printResults(results);
//# sourceMappingURL=calculator.js.map