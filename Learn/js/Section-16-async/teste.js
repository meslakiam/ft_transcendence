
console.log("test file start")

async  function  f1() {
    //
    console.log("f1 start")

    const value = await f2();

    console.log(value);

    console.log("f1 done");
}

function f2() {
    console.log("f2 start")

    const test = fetch("http://localhost:5000/countries/v5/names.common/morocco1")

    console.log("f2 done")
    return test;
}

f1();

console.log("test file done")

