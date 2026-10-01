"use strict";
class ListNode2 {
    value;
    next;
    constructor(value) {
        this.value = value;
    }
}
class LinkedList2 {
    root;
    tail;
    _length = 0;
    add(value) {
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
    forEach(func) {
        let i = this.root;
        while (i) {
            func(i.value);
            i = i.next;
        }
    }
}
const numList = new LinkedList2();
const nameList = new LinkedList2();
numList.add(1);
numList.add(2);
numList.add(3);
numList.add(4);
numList.add(5);
numList.forEach((item) => console.log(item));
