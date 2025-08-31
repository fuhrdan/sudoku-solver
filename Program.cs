//*****************************************************************************
//** 37. Sudoku Solver                                              leetcode **
//*****************************************************************************
//** Digits dance in masks of light,                                         **
//** Bits decide what move is right.                                         **
//** With rows and boxes swiftly scanned,                                    **
//** The puzzle yields to a steady hand.                                     **
//*****************************************************************************
//** The top code is the slower version, bottom faster                       **
//*****************************************************************************

/*
static bool isValid(char **board, int row, int col, char c)
{
    for (int i = 0; i < 9; i++)
    {
        if (board[i][col] == c) return false;
        if (board[row][i] == c) return false;
        if (board[3 * (row / 3) + i / 3][3 * (col / 3) + i % 3] == c) return false;
    }
    return true;
}

static bool solve(char **board, int s)
{
    if (s == 81)
        return true;

    int i = s / 9;
    int j = s % 9;

    if (board[i][j] != '.')
        return solve(board, s + 1);

    for (char c = '1'; c <= '9'; c++)
    {
        if (isValid(board, i, j, c))
        {
            board[i][j] = c;
            if (solve(board, s + 1))
                return true;
            board[i][j] = '.';
        }
    }

    return false;
}

void solveSudoku(char **board, int boardSize, int *boardColSize)
{
    (void)boardSize;   
    (void)boardColSize; 
    solve(board, 0);
}
*/
static int row[9], col[9], box[9];

static inline int getBoxIndex(int r, int c)
{
    return (r / 3) * 3 + (c / 3);
}

static bool solve(char **board, int s)
{
    if (s == 81)
        return true;

    int i = s / 9;
    int j = s % 9;

    if (board[i][j] != '.')
        return solve(board, s + 1);

    int b = getBoxIndex(i, j);

    int used = row[i] | col[j] | box[b];
    for (int num = 1; num <= 9; num++)
    {
        int mask = 1 << (num - 1);
        if (!(used & mask))
        {
            board[i][j] = (char)('0' + num);
            row[i] |= mask;
            col[j] |= mask;
            box[b] |= mask;

            if (solve(board, s + 1))
                return true;

            board[i][j] = '.';
            row[i] ^= mask;
            col[j] ^= mask;
            box[b] ^= mask;
        }
    }

    return false;
}

void solveSudoku(char **board, int boardSize, int *boardColSize)
{
    (void)boardSize;    
    (void)boardColSize; 

    for (int i = 0; i < 9; i++)
    {
        row[i] = col[i] = box[i] = 0;
    }

    for (int i = 0; i < 9; i++)
    {
        for (int j = 0; j < 9; j++)
        {
            if (board[i][j] != '.')
            {
                int num = board[i][j] - '0';
                int mask = 1 << (num - 1);
                int b = getBoxIndex(i, j);
                row[i] |= mask;
                col[j] |= mask;
                box[b] |= mask;
            }
        }
    }

    solve(board, 0);
}