import { ProjectInput } from './components/project-input.js';
import { ProjectList } from './components/project-list.js';
import { test } from './test.js';
new ProjectInput();
new ProjectList('active');
new ProjectList('finished');
const t = new test.TestCls();
console.log(t);
console.log(t.nameTest);
//# sourceMappingURL=app.js.map