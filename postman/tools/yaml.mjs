import { readFileSync } from 'node:fs';

/**
 * Tiny YAML reader for the deliberately small subset used by Postman v3
 * collection files. It supports mappings, sequences, quoted/plain scalars,
 * `{}`/`[]`, and literal/folded block scalars. Keeping it local means the
 * test harness has no npm dependencies.
 */

class Parser {
  constructor(lines) {
    this.lines = lines;
    this.pos = 0;
  }

  parse() {
    this.skipIgnored();
    if (this.pos >= this.lines.length) return null;
    const indent = this.lines[this.pos].indent;
    const value = this.parseNode(indent);
    this.skipIgnored();
    if (this.pos < this.lines.length) {
      const line = this.lines[this.pos];
      throw new Error(`Unexpected YAML content at line ${line.lineNumber}: ${line.raw}`);
    }
    return value;
  }

  parseNode(indent) {
    if (this.isListStart(this.lines[this.pos])) return this.parseList(indent);
    return this.parseMap(indent);
  }

  parseMap(indent) {
    const result = {};
    while (this.pos < this.lines.length) {
      this.skipIgnored();
      if (this.pos >= this.lines.length) break;

      const line = this.lines[this.pos];
      if (line.indent < indent) break;
      if (line.indent > indent) {
        throw new Error(`Bad indentation at line ${line.lineNumber}: ${line.raw}`);
      }
      if (this.isListStart(line)) break;

      const { key, rest } = splitKey(line);
      this.pos += 1;

      if (rest === '') {
        const next = this.nextContentLine();
        if (!next || next.indent <= indent) {
          result[key] = null;
        } else if (this.isListStart(next)) {
          result[key] = this.parseList(next.indent);
        } else {
          result[key] = this.parseMap(next.indent);
        }
      } else if (/^[|>][+-]?\d*$/.test(rest)) {
        result[key] = this.parseBlockScalar(indent, rest);
      } else {
        result[key] = parseScalar(rest);
      }
    }
    return result;
  }

  parseList(indent) {
    const result = [];
    while (this.pos < this.lines.length) {
      this.skipIgnored();
      if (this.pos >= this.lines.length) break;

      const line = this.lines[this.pos];
      if (line.indent !== indent || !this.isListStart(line)) break;

      const firstContent = line.content.replace(/^-\s?/, '');
      const itemLines = [makeLine(firstContent, 0, line.lineNumber)];
      this.pos += 1;

      while (this.pos < this.lines.length) {
        const next = this.lines[this.pos];
        if (next.raw.trim() === '') {
          itemLines.push(makeLine('', 0, next.lineNumber));
          this.pos += 1;
          continue;
        }
        if (next.indent <= indent) break;
        const remove = indent + 2;
        if (next.indent < remove) {
          throw new Error(`Bad sequence indentation at line ${next.lineNumber}: ${next.raw}`);
        }
        const raw = next.raw.slice(remove);
        itemLines.push(makeLine(raw, countIndent(raw), next.lineNumber));
        this.pos += 1;
      }

      const itemParser = new Parser(itemLines);
      result.push(itemParser.parse());
    }
    return result;
  }

  parseBlockScalar(parentIndent, indicator) {
    const rawLines = [];
    while (this.pos < this.lines.length) {
      const line = this.lines[this.pos];
      if (line.raw.trim() === '') {
        rawLines.push('');
        this.pos += 1;
        continue;
      }
      if (line.indent <= parentIndent) break;
      rawLines.push(line.raw);
      this.pos += 1;
    }

    const firstNonEmpty = rawLines.find((line) => line.trim() !== '');
    const contentIndent = firstNonEmpty ? countIndent(firstNonEmpty) : parentIndent + 2;
    let content = rawLines
      .map((line) => (line.trim() === '' ? '' : line.slice(Math.min(contentIndent, countIndent(line)))))
      .join('\n');

    const folded = indicator.startsWith('>');
    if (folded) {
      content = content.replace(/([^\n])\n(?=[^\n])/g, '$1 ');
    }

    if (indicator.startsWith('|-') || indicator.startsWith('>-')) {
      content = content.replace(/\n+$/, '');
    } else if (indicator.startsWith('|+') || indicator.startsWith('>+')) {
      if (!content.endsWith('\n')) content += '\n';
    } else if (!content.endsWith('\n')) {
      content += '\n';
    }
    return content;
  }

  nextContentLine() {
    let index = this.pos;
    while (index < this.lines.length) {
      const line = this.lines[index];
      if (line.raw.trim() !== '' && !line.content.trimStart().startsWith('#')) return line;
      index += 1;
    }
    return null;
  }

  skipIgnored() {
    while (this.pos < this.lines.length) {
      const line = this.lines[this.pos];
      const trimmed = line.content.trimStart();
      if (line.raw.trim() !== '' && !trimmed.startsWith('#')) break;
      this.pos += 1;
    }
  }

  isListStart(line) {
    return line.content === '-' || line.content.startsWith('- ');
  }
}

function makeLine(raw, indent, lineNumber) {
  return { raw, content: raw.slice(indent), indent, lineNumber };
}

function countIndent(raw) {
  const match = raw.match(/^ */);
  return match ? match[0].length : 0;
}

function splitKey(line) {
  const colon = line.content.indexOf(':');
  if (colon === -1) {
    throw new Error(`Expected "key: value" at line ${line.lineNumber}: ${line.raw}`);
  }
  return {
    key: line.content.slice(0, colon).trim(),
    rest: line.content.slice(colon + 1).trim(),
  };
}

function parseScalar(raw) {
  const value = raw.trim();
  if (value === '') return '';
  if (value === '{}') return {};
  if (value === '[]') return [];

  if (value.startsWith('"') && value.endsWith('"')) {
    try {
      return JSON.parse(value);
    } catch {
      return value
        .slice(1, -1)
        .replace(/\\"/g, '"')
        .replace(/\\\\/g, '\\')
        .replace(/\\n/g, '\n')
        .replace(/\\r/g, '\r')
        .replace(/\\t/g, '\t');
    }
  }
  if (value.startsWith("'") && value.endsWith("'")) {
    return value.slice(1, -1).replace(/''/g, "'");
  }
  if (value === 'null' || value === '~') return null;
  if (value === 'true') return true;
  if (value === 'false') return false;
  if (/^-?\d+(?:\.\d+)?$/.test(value)) return Number(value);
  return value;
}

export function parseYaml(text) {
  const normalized = String(text).replace(/^\uFEFF/, '').replace(/\r\n?/g, '\n');
  const lines = normalized.split('\n').map((raw, index) => {
    const indent = countIndent(raw);
    return makeLine(raw, indent, index + 1);
  });
  return new Parser(lines).parse();
}

export function parseYamlFile(path) {
  return parseYaml(readFileSync(path, 'utf8'));
}
