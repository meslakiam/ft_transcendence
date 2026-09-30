type FileSource = { type: "file"; path: string };
const fileSource: FileSource = {
  type: "file",
  path: 'some/path/to/file.csv',
};

type DBSource = {type: "db"; connectionUrl: string };
const dbSource: DBSource = {
  type: "db",
  connectionUrl: 'some-connection-url',
};

type Source = FileSource | DBSource;

function isFile(source: Source) {
  return source.type === "file";
}

function loadData(source: Source) {
  if (isFile(source)) {
    console.log(`open path ${source.path}`);
    return;
  }
  console.log(`connect to database ${source.connectionUrl}`);
}

loadData(fileSource);
console.log();
loadData(dbSource);


class User {
  constructor(public name: string) {}

  join() {
    // ...
  }
}

class Admin {
  constructor(permissions: string[]) {}

  scan() {
    // ...
  }
}

const user = new User('Max');
const admin = new Admin(['ban', 'restore']);

type Entity = User | Admin;

function init(entity: Entity) {
  if (entity instanceof User) {
    entity.join();
    return;
  }
  entity.scan();
}
