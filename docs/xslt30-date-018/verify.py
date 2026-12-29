"""Replay the date-018 qualification against the original case and exclusion ledger."""
import csv
import hashlib
import io
import json
from pathlib import Path
import sys
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(ROOT / 'tools'))
import xslt30_gate as gate


def check(ok, label):
    if not ok:
        raise ValueError(label)


def verify():
    receipt = json.loads((HERE / 'RESULTS.json').read_text(encoding='utf-8'))
    packet = HERE / 'EVIDENCE.zip'
    check(gate.digest(packet) == receipt['archiveSha256'], 'Archive digest')
    historical, old_plan, before, skips = gate.baseline()
    policy, plan, inputs, _ = gate.active_baseline()
    check(policy['corpusCommit'] == receipt['corpusCommit'], 'Fixture revision')
    check(len(inputs) == 12886 and inputs.keys() == before.keys(), 'Fixture paths')
    changed = sorted(k for k in inputs if inputs[k] != before[k])
    check(changed == ['tests/type/date/_date-test-set.xml', 'tests/type/date/date-018.xsl'],
          'Unexpected fixture changes')
    check(len(plan['sets']) == 234 and all(
        item['sha256'] == inputs[item['file']]['sha256'] for item in plan['sets']
    ), 'Test-set hashes')
    with zipfile.ZipFile(ROOT / historical['evidence']) as archive:
        original = gate.reconcile(old_plan, json.loads(archive.read('RUN.json')),
                                  archive.read('stdout.log').decode('utf-8-sig'), skips, historical)
    with zipfile.ZipFile(packet) as archive:
        def read(name):
            return json.loads(archive.read(name))

        run, result, actual = read('RUN.json'), read('GATE.json'), read('PLAN.json')
        source = receipt['sourceCommit']
        check(source == result['sourceCommit'] == run['sourceCommit'], 'Source identity')
        check(run['corpusCommit'] == policy['corpusCommit'], 'Run corpus identity')
        plan.update(sourceCommit=source, sourceBaseCommit=source,
                    sourceIdentity='Clean committed checkout; current gate source identity',
                    wallTimeoutSeconds=policy['wallTimeoutSeconds'],
                    memoryLimitBytes=policy['memoryLimitBytes'])
        check(actual == plan, 'Plan drift')
        check(run['timeoutSeconds'] == 1200 and run['memoryLimitBytes'] == 8589934592,
              'Resource limits')
        check(result['success'] and result['counts'] == historical['counts']
              and result['totalCases'] == 14601, 'Gate result')
        check(result['runtimeUnchanged'] and result['sourceCorpusUnchanged']
              and not any(result['corpusDifferences'].values()), 'Runtime or fixture drift')
        check(read('CORPUS-BEFORE.json') == inputs == read('CORPUS-AFTER.json'), 'Fixture bytes')
        for name in ['stdout.log', 'stderr.log']:
            check(hashlib.sha256(archive.read(name)).hexdigest() == run[name + 'Sha256'], name)
        rows = gate.reconcile(plan, run, archive.read('stdout.log').decode('utf-8-sig'), skips, policy)
        recorded = list(csv.DictReader(io.StringIO(archive.read('outcomes.csv').decode('utf-8'))))
        fields = ['test_set', 'test', 'status', 'catalog_file', 'reason', 'recorded_reason', 'reason_source']

        def ledger(entries):
            return sorted(tuple(entry[key] for key in fields) for entry in entries)

        check(ledger(original) == ledger(rows) == ledger(recorded), 'Case or exclusion drift')
        check(any(r['test_set'] == 'date' and r['test'] == 'date-018' and r['status'] == 'Passed'
                  for r in rows), 'date-018 was not executed successfully')
    print('Verified 14,601 outcomes, 4,380 exclusions with reasons, and 12,886 input files.')


if __name__ == '__main__':
    verify()
