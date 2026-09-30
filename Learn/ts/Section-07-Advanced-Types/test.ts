// type FileData = {
//     path: string;
//     content: string;
// };

// type Status = {
//     isOpen: string;
//     errorMessgae?: string;
// }

// type AccessedFileData = FileData & Status & {
//     source: "local" | "onedrive" | "googledrive";
// }

// type DatabaseData = {
//     connectionUrl: string;
//     credntials: string;
// }

// type AccessedDatabaseData = DatabaseData & Status;



interface FileData {
    path: string;
    content: string;
};

interface Status {
    isOpen: string;
    errorMessgae?: string;
}

interface AccessedFileData extends FileData, Status {
    source: "local" | "onedrive" | "googledrive";
}

interface DatabaseData  {
    connectionUrl: string;
    credntials: string;
}

interface AccessedDatabaseData extends DatabaseData, Status {}