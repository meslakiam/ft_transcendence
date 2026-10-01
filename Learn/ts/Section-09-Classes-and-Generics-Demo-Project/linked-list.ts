class ListNode2<T> {
    next?: ListNode2<T>;

    constructor(public value: T) {}
}

class LinkedList2<T> {
    private root?: ListNode2<T>;
    private tail?: ListNode2<T>;
    
    private _length = 0;

    add(value: T) {
        //create new node from the value
        const node = new ListNode2(value);

        //check the if the Linked list is empty this is will be the first node
        if (!this.root || !this.tail) {
            this.root = node;
            this.tail = node;
            return;
        }

        //add the node as last node
        this.tail.next = node;
        this.tail = node;
        this._length++;
    }

    get length() {
        return this._length;
    }

    forEach(func: (item: T) => void) {
        let i = this.root;
        
        while (i) {
            func(i.value);
            i = i.next;
        }
    }
}

const numList = new LinkedList2<number>();
const nameList = new LinkedList2<string>();

numList.add(1);
numList.add(2);
numList.add(3);
numList.add(4);
numList.add(5);

numList.forEach((item) => console.log(item));
