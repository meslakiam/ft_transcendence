let e, t;
let o =
  ((e = new Map()),
  (t = 0),
  {
    add: function (o, n, a) {
      return (
        !e.has(o) && (e.set(o, { quantity: n, price: a }), (t += a * n), !0)
      );
    },
    remove: function (o) {
      if (!e.has(o)) return !1;
      let n = e.get(o);
      return ((t -= n.quantity * n.price), !0);
    },
    addQuantity: function (o, n) {
      if (!e.has(o)) return !1;
      let a = e.get(o);
      return ((a.quantity += n), (t += a.price * n), !0);
    },
    getTotalPrice: function () {
      return t;
    },
    getCart: function () {
      return new Map(e);
    },
  });
(console.log(o),
  o.add('book', 1, 20),
  o.add('course', 1, 10),
  console.log(o.getTotalPrice()));
let n = o.getCart();
(n.delete('book'), console.log(n, o.getCart()));
let a = new Map();
for (let e of ((a.set('hello', 'world'), a).set('aa', 'aaa').set('zz', 'aaa'),
console.log(a),
a.entries()))
  (console.log(e), console.log(typeof e));
console.log('object');
//# sourceMappingURL=workspace.a02f448e.js.map
