type Operations = {
    readonly add: (a: number, b: number) => number;
    readonly subtract?: (a: number, b: number) => number;
}

type Results<T> = {
    -readonly [key in keyof T]-?: number 
}


let mathOperations: Operations = {
    add(a: number, b: number) {
        return a + b;
    },
    subtract(a: number, b: number) {
        return a - b;
    }
}


let mathResults: Results<Operations> = {
    add: mathOperations.add(1, 2),
    subtract: mathOperations.subtract?.(3, 2) ?? 0
}

console.log(mathResults);
