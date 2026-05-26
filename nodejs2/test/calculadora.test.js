const calculadora = require('../src/calcularodar');

test('sumar 2 + 3 = 5', () => {
    expect(calculadora.sumar(2, 3)).toBe(5);
});

test('restar 10 - 5 = 5', () => {
    expect(calculadora.restar(10, 5)).toBe(5);
});

test('multiplicar 4 * 5 = 20', () => {
    expect(calculadora.multiplicar(4, 5)).toBe(20);
});

test('dividir 20 / 4 = 5', () => {
    expect(calculadora.dividir(20, 4)).toBe(5);
});

test('dividir entre cero genera error', () => {
    expect(() => calculadora.dividir(10, 0))
        .toThrow('No se puede dividir entre cero');
});