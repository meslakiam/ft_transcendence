const userName2 = "alae";

console.log(`Hello ${userName2}`);

type ReadPermissions = 'no-read' | 'read';
type WritePermissions = 'no-write' | 'write';

type filePermissions = `${ReadPermissions}-${WritePermissions}`;

type DataFile = {
    data: string;
    persmissions: filePermissions;
}

type DataFileEventNames = `${keyof DataFile}Change`;

type DataFileEvents = {
    [key in DataFileEventNames]: () => void;
};