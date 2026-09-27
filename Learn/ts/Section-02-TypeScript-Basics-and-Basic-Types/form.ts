// const inputEl = document.getElementById("user-name");


// console.dir(inputEl?.textContent);

// const inputEl = document.getElementById("user-name")!; // this is dengerous if it is null;

// console.dir(inputEl.textContent);



const inputEl = document.getElementById("user-name") as HTMLInputElement | null; // this is dengerous if it is null;

console.dir(inputEl);
console.log(inputEl?.value);


