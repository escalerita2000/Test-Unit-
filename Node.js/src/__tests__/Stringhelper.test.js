const StringHelper = require('../Stringhelper');

describe('StringHelper', () => {
  let helper;

  beforeEach(() => {
    helper = new StringHelper();
  });

  // ─── truncate ────────────────────────────────────────────────────────────────

  describe('truncate(text, maxLength, suffix)', () => {
    test('devuelve el texto original si su longitud es <= maxLength', () => {
      expect(helper.truncate('Hola', 10)).toBe('Hola');
    });

    test('devuelve el texto original cuando longitud == maxLength (borde exacto)', () => {
      expect(helper.truncate('Hola', 4)).toBe('Hola');
    });

    test('trunca y añade el sufijo por defecto "..." cuando supera maxLength', () => {
      expect(helper.truncate('Hola Mundo', 4)).toBe('Hola...');
    });

    test('trunca y añade sufijo personalizado', () => {
      expect(helper.truncate('Hola Mundo', 4, ' [más]')).toBe('Hola [más]');
    });

    test('lanza excepción si maxLength es 0', () => {
      expect(() => helper.truncate('Hola', 0)).toThrow('maxLength debe ser mayor que 0');
    });

    test('lanza excepción si maxLength es negativo', () => {
      expect(() => helper.truncate('Hola', -5)).toThrow('maxLength debe ser mayor que 0');
    });
  });

  // ─── toSlug ──────────────────────────────────────────────────────────────────

  describe('toSlug(text)', () => {
    test('convierte espacios en guiones y pasa a minúsculas', () => {
      expect(helper.toSlug('Hola Mundo 2024')).toBe('hola-mundo-2024');
    });

    test('elimina caracteres especiales (ejemplo del enunciado)', () => {
      expect(helper.toSlug('¡Hola Mundo! 2024')).toBe('hola-mundo-2024');
    });

    test('texto vacío devuelve cadena vacía', () => {
      expect(helper.toSlug('')).toBe('');
    });

    test('múltiples espacios consecutivos producen un solo guion', () => {
      expect(helper.toSlug('foo   bar')).toBe('foo-bar');
    });

    test('texto solo con caracteres especiales devuelve cadena vacía', () => {
      expect(helper.toSlug('!@#$%')).toBe('');
    });
  });

  // ─── countWords ──────────────────────────────────────────────────────────────

  describe('countWords(text)', () => {
    test('cuenta palabras en un texto normal', () => {
      expect(helper.countWords('Hola Mundo')).toBe(2);
    });

    test('maneja múltiples espacios entre palabras', () => {
      expect(helper.countWords('foo   bar   baz')).toBe(3);
    });

    test('texto vacío devuelve 0', () => {
      expect(helper.countWords('')).toBe(0);
    });

    test('texto solo con espacios devuelve 0', () => {
      expect(helper.countWords('     ')).toBe(0);
    });

    test('una sola palabra devuelve 1', () => {
      expect(helper.countWords('hola')).toBe(1);
    });

    test('null devuelve 0', () => {
      expect(helper.countWords(null)).toBe(0);
    });
  });
});