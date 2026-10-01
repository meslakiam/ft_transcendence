"use strict";
class ListNode {
    value;
    prev;
    next;
    constructor(value) {
        this.value = value;
        this.prev = this;
        this.next = this;
    }
}
class LinkedList {
    _head;
    constructor(value) {
        this._head = new ListNode(value);
    }
    get head() {
        return this._head;
    }
    add(value) {
        const node = new ListNode(value);
        let lastNode = this._head.prev;
        lastNode.next = node;
        node.prev = lastNode;
        node.next = this._head;
        this._head.prev = node;
    }
}
const list = new LinkedList("hello");
list.add("world");
list.add("this");
list.add("is");
list.add("a");
list.add("test");
list.add("of");
list.add("linked");
list.add("list");
let currentNode = list.head;
while (currentNode) {
    console.log(currentNode.value);
    currentNode = currentNode.next;
    if (currentNode === list.head) {
        break;
    }
}
