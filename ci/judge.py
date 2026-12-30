"""Compare the failed tests of a trx file with the expected ones. Prints names and counts only."""
import sys
import xml.etree.ElementTree as ET

path, minimum, expected = sys.argv[1], int(sys.argv[2]), set(filter(None, sys.argv[3].split(',')))
ns = '{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}'
results = list(ET.parse(path).getroot().iter(ns + 'UnitTestResult'))
passed = [r.get('testName') for r in results if r.get('outcome') == 'Passed']
failed = {r.get('testName') for r in results if r.get('outcome') == 'Failed'}
other = len(results) - len(passed) - len(failed)
print(f'total={len(results)} passed={len(passed)} failed={len(failed)} other={other}')
for out in ET.parse(path).getroot().iter(ns + 'StdOut'):
    for line in (out.text or '').splitlines():
        if line.startswith('RESULT '):
            print(line)
for r in results:
    if r.get('outcome') == 'Failed':
        text = ' '.join((r.findtext(f'.//{ns}Message') or '').split())
        print('failed:', r.get('testName'), '|', text[:200])
if len(results) < minimum or failed != expected:
    sys.exit(f'UNEXPECTED: wanted at least {minimum} tests and exactly these failures: {sorted(expected)}')
print('as expected')
