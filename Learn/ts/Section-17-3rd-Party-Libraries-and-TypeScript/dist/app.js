// import _ from "lodash"
// const arr = [1, 2, 3, 4, 5, 6];
// console.log(_.chunk(arr, 2));
import fs from "node:fs";
import { z } from "zod";
const DataSchema = z.object({
    title: z.string(),
    id: z.number(),
    nums: z.array(z.string())
});
function printData(data) {
    console.log(data);
}
const content = fs.readFileSync("data.json", "utf-8");
const data = DataSchema.parse(JSON.parse(content));
printData(data);
//# sourceMappingURL=app.js.map