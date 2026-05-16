import { useEffect, useState } from "react";
import {
  getAllLprs,
  getAlternativeById,
  generatePairwise,
  getPairwiseByLpr,
  getPairwiseRanking,
} from "../api/api";
import "../styles/pairwise.css";

const PairwiseDecisionPage = () => {
  const [lprs, setLprs] = useState<any[]>([]);
  const [selectedLpr, setSelectedLpr] = useState(0);
  const [comparisons, setComparisons] = useState<any[]>([]);
  const [alternativeNames, setAlternativeNames] = useState<
    Record<number, string>
  >({});
  const [ranking, setRanking] = useState<any[]>([]);

  useEffect(() => {
    loadLprs();
  }, []);

  const loadLprs = async () => {
    const response = await getAllLprs();
    setLprs(response.data);
  };

  const loadComparisons = async (lprId: number) => {
    const response = await getPairwiseByLpr(lprId);

    setComparisons(response.data);

    const ids = new Set<number>();

    response.data.forEach((x: any) => {
      ids.add(x.alternative1Id);
      ids.add(x.alternative2Id);
    });

    const names: Record<number, string> = {};

    for (const id of ids) {
      const alt = await getAlternativeById(id);
      names[id] = alt.data.name;
    }

    setAlternativeNames(names);
    await loadRanking(lprId);
  };

  const handleGenerate = async () => {
    await generatePairwise(selectedLpr);
    await loadComparisons(selectedLpr);
  };

  const getMatrixValue = (alt1: number, alt2: number) => {
    if (alt1 === alt2) return "-";

    const comparison = comparisons.find(
      (x) => x.alternative1Id === alt1 && x.alternative2Id === alt2,
    );

    if (comparison) return comparison.result;

    const reverse = comparisons.find(
      (x) => x.alternative1Id === alt2 && x.alternative2Id === alt1,
    );

    if (!reverse) return "";

    return reverse.result === ">" ? "<" : ">";
  };

  const alternativeIds = [
    ...new Set(
      comparisons.flatMap((x) => [x.alternative1Id, x.alternative2Id]),
    ),
  ];

  const loadRanking = async (lprId: number) => {
    const response = await getPairwiseRanking(lprId);

    setRanking(response.data);
  };

  return (
    <div className="pairwise-container">
      <div className="pairwise-card">
        <h2>Pairwise Decision</h2>

        <div className="controls">
          <select
            value={selectedLpr}
            onChange={async (e) => {
              const lprId = Number(e.target.value);

              setSelectedLpr(lprId);

              if (lprId > 0) {
                await loadComparisons(lprId);
              }
            }}
          >
            <option value={0}>Select LPR</option>

            {lprs.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>

          <button onClick={handleGenerate}>Generate Pairwise Result</button>
        </div>

        <h3>Pairwise Comparison Matrix</h3>

        <table>
          <thead>
            <tr>
              <th></th>

              {alternativeIds.map((id) => (
                <th key={id}>{alternativeNames[id]}</th>
              ))}
            </tr>
          </thead>

          <tbody>
            {alternativeIds.map((rowId) => (
              <tr key={rowId}>
                <td>{alternativeNames[rowId]}</td>

                {alternativeIds.map((colId) => (
                  <td key={colId}>{getMatrixValue(rowId, colId)}</td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
        <h3>Top Alternatives</h3>

        <table>
          <thead>
            <tr>
              <th>Rank</th>
              <th>Alternative</th>
              <th>Wins</th>
            </tr>
          </thead>

          <tbody>
            {ranking.map((item) => (
              <tr key={item.alternativeId}>
                <td>{item.rank}</td>

                <td>{item.alternativeName}</td>

                <td>{item.wins}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default PairwiseDecisionPage;
