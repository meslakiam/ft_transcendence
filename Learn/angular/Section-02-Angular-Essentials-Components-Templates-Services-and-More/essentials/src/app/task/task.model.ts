export interface TaskModel  {
    id: string;
    userId: string;
    name: string;
    summary: string;
    dueDate: Date;
}

export interface NewTaskModel {
    title: string;
    summary: string;
    dueDate: Date;
}