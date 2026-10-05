// import _ from "lodash"

// const arr = [1, 2, 3, 4, 5, 6];

// console.log(_.chunk(arr, 2));

import fs from "node:fs"
import { z, ZodNumber } from "zod" 

const DataSchema = z.object({
    title: z.string(),
    id: z.number(),
    nums: z.array(z.string())
})

type Data = z.infer<typeof DataSchema>

function printData(data: Data) {
    console.log(data);
}

const content = fs.readFileSync("data.json", "utf-8");


const data = DataSchema.parse(JSON.parse(content));
printData(data);